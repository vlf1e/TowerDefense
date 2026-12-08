using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using TowerDefense.Core;
using TowerDefense.Data;

namespace TowerDefense.UI
{
    public class BalanceEditorUI : MonoBehaviour
    {
        public static BalanceEditorUI Instance { get; private set; }

        [Header("Scene References")]
        [SerializeField] private GameObject panel;
        [SerializeField] private Button closeBtn;
        [SerializeField] private Button tabTowersBtn;
        [SerializeField] private Button tabEnemiesBtn;
        [SerializeField] private Image towerTabBtnImg;
        [SerializeField] private Image enemyTabBtnImg;

        [Header("Tower Controls")]
        [SerializeField] private GameObject towerControlsGroup;
        [SerializeField] private Button subTabArcher;
        [SerializeField] private Button subTabFrost;
        [SerializeField] private Button subTabMortar;
        [SerializeField] private InputField towerDmgField;
        [SerializeField] private InputField towerCooldownField;
        [SerializeField] private InputField towerRangeField;
        [SerializeField] private InputField towerCostField;
        [SerializeField] private Text towerDpsCalcText;

        [Header("Enemy Controls")]
        [SerializeField] private GameObject enemyControlsGroup;
        [SerializeField] private Button subTabGrunt;
        [SerializeField] private Button subTabScout;
        [SerializeField] private Button subTabGolem;
        [SerializeField] private InputField enemyHpField;
        [SerializeField] private InputField enemySpeedField;
        [SerializeField] private InputField enemyRewardField;
        [SerializeField] private InputField enemyBaseDmgField;
        [SerializeField] private Text enemyThreatCalcText;

        [Header("Action Buttons")]
        [SerializeField] private Button applyBtn;
        [SerializeField] private Button resetBtn;

        private bool _isTowerTab = true;
        private TowerType _selectedTowerType = TowerType.Archer;
        private EnemyType _selectedEnemyType = EnemyType.Grunt;
        private bool _isSyncingFields = false;
        private bool _lastEditedCost = false;
        private bool _lastEditedEnemyHealth = false;
        private bool _lastEditedEnemySpeed = false;

        public void SetupInEditor(
            GameObject rootPanel, Button closeB, Button tabTowers, Button tabEnemies, Image tTabImg, Image eTabImg,
            GameObject tGroup, Button bArch, Button bFr, Button bMort, InputField tDmg, InputField tCd, InputField tRange, InputField tCost, Text tDps,
            GameObject eGroup, Button bGr, Button bSc, Button bGol, InputField eHp, InputField eSpd, InputField eRew, InputField eDmg,
            Button bApply, Button bReset
        )
        {
            panel = rootPanel;
            closeBtn = closeB;
            tabTowersBtn = tabTowers;
            tabEnemiesBtn = tabEnemies;
            towerTabBtnImg = tTabImg;
            enemyTabBtnImg = eTabImg;

            towerControlsGroup = tGroup;
            subTabArcher = bArch;
            subTabFrost = bFr;
            subTabMortar = bMort;
            towerDmgField = tDmg;
            towerCooldownField = tCd;
            towerRangeField = tRange;
            towerCostField = tCost;
            towerDpsCalcText = tDps;

            enemyControlsGroup = eGroup;
            subTabGrunt = bGr;
            subTabScout = bSc;
            subTabGolem = bGol;
            enemyHpField = eHp;
            enemySpeedField = eSpd;
            enemyRewardField = eRew;
            enemyBaseDmgField = eDmg;

            applyBtn = bApply;
            resetBtn = bReset;
        }

        private void Awake()
        {
            Instance = this;

            if (panel == null)
            {
                BuildUI();
            }
            else
            {
                BindListeners();
            }

            if (panel != null)
            {
                EnsureEnemyThreatText();
                panel.SetActive(false);
            }
        }

        private void EnsureEnemyThreatText()
        {
            if (enemyThreatCalcText != null || enemyControlsGroup == null) return;

            Transform existing = enemyControlsGroup.transform.Find("ThreatCalc");
            if (existing != null)
            {
                enemyThreatCalcText = existing.GetComponent<Text>();
                if (enemyThreatCalcText != null) return;
            }

            Font defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (defaultFont == null) defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            enemyThreatCalcText = CreateUIText("ThreatCalc", enemyControlsGroup.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -265), new Vector2(460, 26), defaultFont, "Угроза: 80.0 | Связь с башнями: x1.00", 15, Color.yellow, TextAnchor.MiddleCenter);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void BindListeners()
        {
            if (closeBtn != null)
            {
                closeBtn.onClick.RemoveAllListeners();
                closeBtn.onClick.AddListener(() => panel.SetActive(false));
            }

            if (tabTowersBtn != null)
            {
                tabTowersBtn.onClick.RemoveAllListeners();
                tabTowersBtn.onClick.AddListener(() => SwitchMainTab(true));
            }

            if (tabEnemiesBtn != null)
            {
                tabEnemiesBtn.onClick.RemoveAllListeners();
                tabEnemiesBtn.onClick.AddListener(() => SwitchMainTab(false));
            }

            if (subTabArcher != null)
            {
                subTabArcher.onClick.RemoveAllListeners();
                subTabArcher.onClick.AddListener(() => SelectTowerSubTab(TowerType.Archer));
            }
            if (subTabFrost != null)
            {
                subTabFrost.onClick.RemoveAllListeners();
                subTabFrost.onClick.AddListener(() => SelectTowerSubTab(TowerType.Frost));
            }
            if (subTabMortar != null)
            {
                subTabMortar.onClick.RemoveAllListeners();
                subTabMortar.onClick.AddListener(() => SelectTowerSubTab(TowerType.Mortar));
            }

            if (subTabGrunt != null)
            {
                subTabGrunt.onClick.RemoveAllListeners();
                subTabGrunt.onClick.AddListener(() => SelectEnemySubTab(EnemyType.Grunt));
            }
            if (subTabScout != null)
            {
                subTabScout.onClick.RemoveAllListeners();
                subTabScout.onClick.AddListener(() => SelectEnemySubTab(EnemyType.Scout));
            }
            if (subTabGolem != null)
            {
                subTabGolem.onClick.RemoveAllListeners();
                subTabGolem.onClick.AddListener(() => SelectEnemySubTab(EnemyType.Golem));
            }

            if (towerDmgField != null)
            {
                towerDmgField.onValueChanged.RemoveAllListeners();
                towerDmgField.onValueChanged.AddListener((s) => OnCombatStatFieldChanged());
            }
            if (towerCooldownField != null)
            {
                towerCooldownField.onValueChanged.RemoveAllListeners();
                towerCooldownField.onValueChanged.AddListener((s) => OnCombatStatFieldChanged());
            }
            if (towerRangeField != null)
            {
                towerRangeField.onValueChanged.RemoveAllListeners();
                towerRangeField.onValueChanged.AddListener((s) => OnCombatStatFieldChanged());
            }
            if (towerCostField != null)
            {
                towerCostField.onValueChanged.RemoveAllListeners();
                towerCostField.onValueChanged.AddListener((s) => OnCostFieldChanged());
            }

            if (enemyHpField != null)
            {
                enemyHpField.onValueChanged.RemoveAllListeners();
                enemyHpField.onValueChanged.AddListener((s) => OnEnemyHealthFieldChanged());
            }
            if (enemySpeedField != null)
            {
                enemySpeedField.onValueChanged.RemoveAllListeners();
                enemySpeedField.onValueChanged.AddListener((s) => OnEnemySpeedFieldChanged());
            }
            if (enemyRewardField != null)
            {
                enemyRewardField.onValueChanged.RemoveAllListeners();
                enemyRewardField.onValueChanged.AddListener((s) => { if (!_isSyncingFields) { _lastEditedEnemyHealth = false; _lastEditedEnemySpeed = false; } });
            }
            if (enemyBaseDmgField != null)
            {
                enemyBaseDmgField.onValueChanged.RemoveAllListeners();
                enemyBaseDmgField.onValueChanged.AddListener((s) => { if (!_isSyncingFields) { _lastEditedEnemyHealth = false; _lastEditedEnemySpeed = false; } });
            }

            if (applyBtn != null)
            {
                applyBtn.onClick.RemoveAllListeners();
                applyBtn.onClick.AddListener(OnApplyClicked);
            }
            if (resetBtn != null)
            {
                resetBtn.onClick.RemoveAllListeners();
                resetBtn.onClick.AddListener(OnResetDefaultsClicked);
            }
        }

        private void Start()
        {
            LoadCurrentTowerData();
            LoadCurrentEnemyData();
        }

        public void ToggleVisibility()
        {
            if (panel == null) return;
            bool show = !panel.activeSelf;
            panel.SetActive(show);
            if (show)
            {
                RefreshCurrentView();
            }
        }

        private void BuildUI()
        {
            Font defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (defaultFont == null) defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

            panel = CreateUIObject("BalanceEditorPanel", transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(580, 500));
            Image bg = panel.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.12f, 0.17f, 0.98f);

            CreateUIText("Title", panel.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-10, -25), new Vector2(450, 35), defaultFont, "⚙ РЕДАКТОР БАЛАНСА ХАРАКТЕРИСТИК", 19, new Color(1f, 0.8f, 0.3f), TextAnchor.MiddleCenter);

            closeBtn = CreateUIButton("CloseBtn", panel.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-15, -15), new Vector2(35, 35), "✕", defaultFont, 18, new Color(0.8f, 0.25f, 0.25f));

            GameObject mainTabs = CreateUIObject("MainTabs", panel.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -70), new Vector2(400, 40));
            tabTowersBtn = CreateUIButton("TabTowers", mainTabs.transform, new Vector2(0, 0), new Vector2(0.5f, 1), new Vector2(0, 0), Vector2.zero, new Vector2(-5, 0), "БАШНИ", defaultFont, 16, new Color(0.2f, 0.5f, 0.8f));
            tabEnemiesBtn = CreateUIButton("TabEnemies", mainTabs.transform, new Vector2(0.5f, 0), new Vector2(1, 1), new Vector2(0, 0), new Vector2(5, 0), new Vector2(-5, 0), "ВРАГИ", defaultFont, 16, new Color(0.25f, 0.3f, 0.38f));

            towerTabBtnImg = tabTowersBtn.GetComponent<Image>();
            enemyTabBtnImg = tabEnemiesBtn.GetComponent<Image>();

            // Tower Group
            towerControlsGroup = CreateUIObject("TowerGroup", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -16), new Vector2(520, 310));

            GameObject subTabsT = CreateUIObject("SubTabsT", towerControlsGroup.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -10), new Vector2(480, 36));
            subTabArcher = CreateUIButton("BtnArcher", subTabsT.transform, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0.5f), Vector2.zero, new Vector2(154, 0), "Стрелковая", defaultFont, 14, new Color(0.2f, 0.6f, 0.85f));
            subTabFrost = CreateUIButton("BtnFrost", subTabsT.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(154, 0), "Ледяная", defaultFont, 14, new Color(0.25f, 0.35f, 0.45f));
            subTabMortar = CreateUIButton("BtnMortar", subTabsT.transform, new Vector2(1, 0), new Vector2(1, 1), new Vector2(1, 0.5f), Vector2.zero, new Vector2(154, 0), "Мортира", defaultFont, 14, new Color(0.25f, 0.35f, 0.45f));

            towerDmgField = CreateInputFieldRow("DmgRow", towerControlsGroup.transform, -65, "Урон за выстрел (Damage):", "12", defaultFont);
            towerCooldownField = CreateInputFieldRow("CdRow", towerControlsGroup.transform, -115, "Кулдаун атаки, сек (Cooldown):", "0.6", defaultFont);
            towerRangeField = CreateInputFieldRow("RangeRow", towerControlsGroup.transform, -165, "Дальность стрельбы (Range):", "3.2", defaultFont);
            towerCostField = CreateInputFieldRow("CostRow", towerControlsGroup.transform, -215, "Стоимость в золоте (главная):", "100", defaultFont);

            towerDpsCalcText = CreateUIText("DpsCalc", towerControlsGroup.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -265), new Vector2(460, 26), defaultFont, "Расчетный DPS: 20.0 ед/сек", 15, Color.yellow, TextAnchor.MiddleCenter);

            // Enemy Group
            enemyControlsGroup = CreateUIObject("EnemyGroup", panel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -16), new Vector2(520, 310));

            GameObject subTabsE = CreateUIObject("SubTabsE", enemyControlsGroup.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -10), new Vector2(480, 36));
            subTabGrunt = CreateUIButton("BtnGrunt", subTabsE.transform, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0.5f), Vector2.zero, new Vector2(154, 0), "Пехотинец", defaultFont, 14, new Color(0.85f, 0.35f, 0.25f));
            subTabScout = CreateUIButton("BtnScout", subTabsE.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 1), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(154, 0), "Скаут", defaultFont, 14, new Color(0.25f, 0.35f, 0.45f));
            subTabGolem = CreateUIButton("BtnGolem", subTabsE.transform, new Vector2(1, 0), new Vector2(1, 1), new Vector2(1, 0.5f), Vector2.zero, new Vector2(154, 0), "Голем", defaultFont, 14, new Color(0.25f, 0.35f, 0.45f));

            enemyHpField = CreateInputFieldRow("HpRow", enemyControlsGroup.transform, -65, "Здоровье Max HP (главная):", "80", defaultFont);
            enemySpeedField = CreateInputFieldRow("SpeedRow", enemyControlsGroup.transform, -115, "Скорость перемещения (Speed):", "1.5", defaultFont);
            enemyRewardField = CreateInputFieldRow("RewardRow", enemyControlsGroup.transform, -165, "Награда за убийство (Gold):", "20", defaultFont);
            enemyBaseDmgField = CreateInputFieldRow("BaseDmgRow", enemyControlsGroup.transform, -215, "Урон по базе C (Damage):", "1", defaultFont);
            enemyThreatCalcText = CreateUIText("ThreatCalc", enemyControlsGroup.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -265), new Vector2(460, 26), defaultFont, "Угроза: 80.0 | Связь с башнями: x1.00", 15, Color.yellow, TextAnchor.MiddleCenter);

            enemyControlsGroup.SetActive(false);

            GameObject bottomBar = CreateUIObject("BottomBar", panel.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 20), new Vector2(480, 48));
            applyBtn = CreateUIButton("ApplyBtn", bottomBar.transform, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0.5f), Vector2.zero, new Vector2(280, 0), "✔ ПРИМЕНИТЬ ИЗМЕНЕНИЯ", defaultFont, 16, new Color(0.2f, 0.65f, 0.3f));
            resetBtn = CreateUIButton("ResetBtn", bottomBar.transform, new Vector2(1, 0), new Vector2(1, 1), new Vector2(1, 0.5f), Vector2.zero, new Vector2(184, 0), "↺ СБРОСИТЬ", defaultFont, 15, new Color(0.55f, 0.45f, 0.2f));

            BindListeners();
        }

        private void SwitchMainTab(bool isTowers)
        {
            _isTowerTab = isTowers;
            if (towerControlsGroup != null) towerControlsGroup.SetActive(isTowers);
            if (enemyControlsGroup != null) enemyControlsGroup.SetActive(!isTowers);

            if (towerTabBtnImg != null) towerTabBtnImg.color = isTowers ? new Color(0.2f, 0.5f, 0.8f) : new Color(0.25f, 0.3f, 0.38f);
            if (enemyTabBtnImg != null) enemyTabBtnImg.color = !isTowers ? new Color(0.2f, 0.5f, 0.8f) : new Color(0.25f, 0.3f, 0.38f);

            RefreshCurrentView();
        }

        private void SelectTowerSubTab(TowerType type)
        {
            _selectedTowerType = type;
            if (subTabArcher != null) subTabArcher.GetComponent<Image>().color = (type == TowerType.Archer) ? new Color(0.2f, 0.6f, 0.85f) : new Color(0.25f, 0.35f, 0.45f);
            if (subTabFrost != null) subTabFrost.GetComponent<Image>().color = (type == TowerType.Frost) ? new Color(0.2f, 0.6f, 0.85f) : new Color(0.25f, 0.35f, 0.45f);
            if (subTabMortar != null) subTabMortar.GetComponent<Image>().color = (type == TowerType.Mortar) ? new Color(0.2f, 0.6f, 0.85f) : new Color(0.25f, 0.35f, 0.45f);
            LoadCurrentTowerData();
        }

        private void SelectEnemySubTab(EnemyType type)
        {
            _selectedEnemyType = type;
            if (subTabGrunt != null) subTabGrunt.GetComponent<Image>().color = (type == EnemyType.Grunt) ? new Color(0.85f, 0.35f, 0.25f) : new Color(0.25f, 0.35f, 0.45f);
            if (subTabScout != null) subTabScout.GetComponent<Image>().color = (type == EnemyType.Scout) ? new Color(0.85f, 0.35f, 0.25f) : new Color(0.25f, 0.35f, 0.45f);
            if (subTabGolem != null) subTabGolem.GetComponent<Image>().color = (type == EnemyType.Golem) ? new Color(0.85f, 0.35f, 0.25f) : new Color(0.25f, 0.35f, 0.45f);
            LoadCurrentEnemyData();
        }

        private void RefreshCurrentView()
        {
            if (_isTowerTab) LoadCurrentTowerData();
            else LoadCurrentEnemyData();
        }

        private void LoadCurrentTowerData()
        {
            if (GameBalanceManager.Instance == null) return;
            TowerConfig cfg = GameBalanceManager.Instance.GetTowerConfig(_selectedTowerType);
            if (cfg != null)
            {
                _isSyncingFields = true;
                _lastEditedCost = false;
                if (towerDmgField != null) towerDmgField.text = cfg.damage.ToString("F1", CultureInfo.InvariantCulture);
                if (towerCooldownField != null) towerCooldownField.text = cfg.attackCooldown.ToString("F2", CultureInfo.InvariantCulture);
                if (towerRangeField != null) towerRangeField.text = cfg.range.ToString("F1", CultureInfo.InvariantCulture);
                if (towerCostField != null) towerCostField.text = cfg.cost.ToString();
                _isSyncingFields = false;
                UpdateTowerSummaryText(cfg);
            }
        }

        private void LoadCurrentEnemyData()
        {
            if (GameBalanceManager.Instance == null) return;
            EnemyConfig cfg = GameBalanceManager.Instance.GetEnemyConfig(_selectedEnemyType);
            if (cfg != null)
            {
                _isSyncingFields = true;
                _lastEditedEnemyHealth = false;
                _lastEditedEnemySpeed = false;
                if (enemyHpField != null) enemyHpField.text = cfg.maxHealth.ToString("F0", CultureInfo.InvariantCulture);
                if (enemySpeedField != null) enemySpeedField.text = cfg.moveSpeed.ToString("F1", CultureInfo.InvariantCulture);
                if (enemyRewardField != null) enemyRewardField.text = cfg.goldReward.ToString();
                if (enemyBaseDmgField != null) enemyBaseDmgField.text = cfg.baseDamage.ToString();
                _isSyncingFields = false;
                UpdateEnemySummaryText(cfg);
            }
        }

        private void OnCombatStatFieldChanged()
        {
            if (_isSyncingFields || GameBalanceManager.Instance == null) return;
            TowerConfig baseCfg = GameBalanceManager.Instance.GetTowerConfig(_selectedTowerType);
            if (baseCfg == null) return;

            if (!TryParseFloat(towerDmgField != null ? towerDmgField.text : "", out float dmg) ||
                !TryParseFloat(towerCooldownField != null ? towerCooldownField.text : "", out float cd) ||
                !TryParseFloat(towerRangeField != null ? towerRangeField.text : "", out float range))
            {
                return;
            }

            TowerConfig preview = baseCfg.Clone();
            preview.damage = Mathf.Max(0.1f, dmg);
            preview.attackCooldown = Mathf.Max(0.1f, cd);
            preview.range = Mathf.Max(1f, range);
            preview.RecalculateEconomyFromStats();

            _lastEditedCost = false;
            _isSyncingFields = true;
            if (towerCostField != null) towerCostField.text = preview.cost.ToString();
            _isSyncingFields = false;

            UpdateTowerSummaryText(preview);
        }

        private void OnCostFieldChanged()
        {
            if (_isSyncingFields || GameBalanceManager.Instance == null) return;
            TowerConfig baseCfg = GameBalanceManager.Instance.GetTowerConfig(_selectedTowerType);
            if (baseCfg == null) return;

            if (!int.TryParse(towerCostField != null ? towerCostField.text : "", out int newCost) || newCost < 10)
            {
                return;
            }

            TowerConfig preview = baseCfg.Clone();
            preview.RecalculateFromMainCost(newCost);

            _lastEditedCost = true;
            _isSyncingFields = true;
            if (towerDmgField != null) towerDmgField.text = preview.damage.ToString("F1", CultureInfo.InvariantCulture);
            if (towerCooldownField != null) towerCooldownField.text = preview.attackCooldown.ToString("F2", CultureInfo.InvariantCulture);
            if (towerRangeField != null) towerRangeField.text = preview.range.ToString("F1", CultureInfo.InvariantCulture);
            _isSyncingFields = false;

            UpdateTowerSummaryText(preview);
        }

        private void OnEnemyHealthFieldChanged()
        {
            if (_isSyncingFields || GameBalanceManager.Instance == null) return;
            EnemyConfig baseCfg = GameBalanceManager.Instance.GetEnemyConfig(_selectedEnemyType);
            if (baseCfg == null) return;

            if (!TryParseFloat(enemyHpField != null ? enemyHpField.text : "", out float hp) || hp < 5f)
            {
                return;
            }

            EnemyConfig preview = baseCfg.Clone();
            preview.RecalculateFromMainHealth(hp);

            _lastEditedEnemyHealth = true;
            _lastEditedEnemySpeed = false;
            _isSyncingFields = true;
            if (enemySpeedField != null) enemySpeedField.text = preview.moveSpeed.ToString("F1", CultureInfo.InvariantCulture);
            if (enemyRewardField != null) enemyRewardField.text = preview.goldReward.ToString();
            if (enemyBaseDmgField != null) enemyBaseDmgField.text = preview.baseDamage.ToString();
            _isSyncingFields = false;

            UpdateEnemySummaryText(preview);
        }

        private void OnEnemySpeedFieldChanged()
        {
            if (_isSyncingFields || GameBalanceManager.Instance == null) return;
            EnemyConfig baseCfg = GameBalanceManager.Instance.GetEnemyConfig(_selectedEnemyType);
            if (baseCfg == null) return;

            if (!TryParseFloat(enemyHpField != null ? enemyHpField.text : "", out float hp) ||
                !TryParseFloat(enemySpeedField != null ? enemySpeedField.text : "", out float spd))
            {
                return;
            }

            EnemyConfig preview = baseCfg.Clone();
            preview.maxHealth = Mathf.Max(5f, hp);
            preview.moveSpeed = Mathf.Max(0.2f, spd);
            preview.RecalculateDerivedRewardAndDamage();

            _lastEditedEnemyHealth = false;
            _lastEditedEnemySpeed = true;
            _isSyncingFields = true;
            if (enemyRewardField != null) enemyRewardField.text = preview.goldReward.ToString();
            if (enemyBaseDmgField != null) enemyBaseDmgField.text = preview.baseDamage.ToString();
            _isSyncingFields = false;

            UpdateEnemySummaryText(preview);
        }

        private void UpdateTowerSummaryText(TowerConfig cfg)
        {
            if (towerDpsCalcText != null && cfg != null)
            {
                towerDpsCalcText.text = $"DPS: {cfg.DPS:F1} | Мощь: {cfg.EffectivePower:F1} | Улучш: {cfg.upgradeCost}";
            }
        }

        private void UpdateEnemySummaryText(EnemyConfig cfg)
        {
            if (enemyThreatCalcText != null && cfg != null)
            {
                float ratio = (GameBalanceManager.Instance != null) ? GameBalanceManager.Instance.CurrentTowerPowerRatio : 1f;
                enemyThreatCalcText.text = $"Угроза: {cfg.ThreatScore:F1} | Связь с башнями: x{ratio:F2}";
            }
        }

        private static bool TryParseFloat(string input, out float value)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                value = 0f;
                return false;
            }

            string normalized = input.Trim().Replace(',', '.');
            return float.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private void OnApplyClicked()
        {
            if (GameBalanceManager.Instance == null) return;

            if (_isTowerTab)
            {
                TowerConfig cfg = GameBalanceManager.Instance.GetTowerConfig(_selectedTowerType);
                if (cfg != null)
                {
                    TowerConfig updated = cfg.Clone();
                    if (_lastEditedCost && towerCostField != null && int.TryParse(towerCostField.text, out int cost))
                    {
                        updated.RecalculateFromMainCost(Mathf.Max(10, cost));
                    }
                    else
                    {
                        if (towerDmgField != null && TryParseFloat(towerDmgField.text, out float dmg)) updated.damage = Mathf.Max(0.1f, dmg);
                        if (towerCooldownField != null && TryParseFloat(towerCooldownField.text, out float cd)) updated.attackCooldown = Mathf.Max(0.1f, cd);
                        if (towerRangeField != null && TryParseFloat(towerRangeField.text, out float range)) updated.range = Mathf.Max(1f, range);
                        updated.RecalculateEconomyFromStats();
                    }

                    GameBalanceManager.Instance.UpdateTowerConfig(_selectedTowerType, updated);
                    LoadCurrentTowerData();
                }
            }
            else
            {
                EnemyConfig cfg = GameBalanceManager.Instance.GetEnemyConfig(_selectedEnemyType);
                if (cfg != null)
                {
                    EnemyConfig updated = cfg.Clone();
                    if (_lastEditedEnemyHealth && enemyHpField != null && TryParseFloat(enemyHpField.text, out float hpMain))
                    {
                        updated.RecalculateFromMainHealth(hpMain);
                    }
                    else if (_lastEditedEnemySpeed)
                    {
                        if (enemyHpField != null && TryParseFloat(enemyHpField.text, out float hp)) updated.maxHealth = Mathf.Max(5f, hp);
                        if (enemySpeedField != null && TryParseFloat(enemySpeedField.text, out float spd)) updated.moveSpeed = Mathf.Max(0.2f, spd);
                        updated.RecalculateDerivedRewardAndDamage();
                    }
                    else
                    {
                        if (enemyHpField != null && TryParseFloat(enemyHpField.text, out float hp)) updated.maxHealth = Mathf.Max(5f, hp);
                        if (enemySpeedField != null && TryParseFloat(enemySpeedField.text, out float spd)) updated.moveSpeed = Mathf.Max(0.2f, spd);
                        if (enemyRewardField != null && int.TryParse(enemyRewardField.text, out int rew)) updated.goldReward = Mathf.Max(1, rew);
                        if (enemyBaseDmgField != null && int.TryParse(enemyBaseDmgField.text, out int bd)) updated.baseDamage = Mathf.Max(1, bd);
                    }

                    GameBalanceManager.Instance.UpdateEnemyConfig(_selectedEnemyType, updated);
                    LoadCurrentEnemyData();
                }
            }
        }

        private void OnResetDefaultsClicked()
        {
            if (GameBalanceManager.Instance != null)
            {
                GameBalanceManager.Instance.ResetToDefaults();
                RefreshCurrentView();
            }
        }

        public InputField CreateInputFieldRow(string name, Transform parent, float yPos, string label, string defaultVal, Font font)
        {
            GameObject row = CreateUIObject(name, parent, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, yPos), new Vector2(480, 36));

            CreateUIText("Label", row.transform, new Vector2(0, 0), new Vector2(0.65f, 1), new Vector2(0, 0.5f), Vector2.zero, Vector2.zero, font, label, 15, Color.white, TextAnchor.MiddleLeft);

            GameObject inputObj = CreateUIObject("Input", row.transform, new Vector2(0.68f, 0), new Vector2(1, 1), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            Image inputBg = inputObj.AddComponent<Image>();
            inputBg.color = new Color(0.2f, 0.24f, 0.32f);

            InputField inputField = inputObj.AddComponent<InputField>();

            GameObject textObj = CreateUIObject("Text", inputObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(10, 0), new Vector2(-20, 0));
            Text t = textObj.AddComponent<Text>();
            t.font = font;
            t.fontSize = 15;
            t.color = Color.white;
            t.alignment = TextAnchor.MiddleLeft;

            inputField.textComponent = t;
            inputField.text = defaultVal;

            return inputField;
        }

        public GameObject CreateUIObject(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            GameObject obj = new GameObject(name, typeof(RectTransform));
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            return obj;
        }

        public Text CreateUIText(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 sizeDelta, Font font, string text, int fontSize, Color color, TextAnchor align)
        {
            GameObject obj = CreateUIObject(name, parent, anchorMin, anchorMax, pivot, anchoredPos, sizeDelta);
            Text t = obj.AddComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = fontSize;
            t.color = color;
            t.alignment = align;
            return t;
        }

        public Button CreateUIButton(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 sizeDelta, string label, Font font, int fontSize, Color bgColor)
        {
            GameObject obj = CreateUIObject(name, parent, anchorMin, anchorMax, pivot, anchoredPos, sizeDelta);
            Image img = obj.AddComponent<Image>();
            img.color = bgColor;

            Button btn = obj.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.highlightedColor = bgColor * 1.2f;
            cb.pressedColor = bgColor * 0.8f;
            btn.colors = cb;

            CreateUIText("Text", obj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, font, label, fontSize, Color.white, TextAnchor.MiddleCenter);

            return btn;
        }
    }
}
