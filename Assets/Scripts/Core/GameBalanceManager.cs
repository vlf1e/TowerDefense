using System;
using System.Collections.Generic;
using UnityEngine;
using TowerDefense.Data;

namespace TowerDefense.Core
{
    public class GameBalanceManager : MonoBehaviour
    {
        public static GameBalanceManager Instance { get; private set; }

        public event Action<TowerType, TowerConfig> OnTowerBalanceUpdated;
        public event Action<EnemyType, EnemyConfig> OnEnemyBalanceUpdated;
        public event Action OnBalanceResetToDefaults;

        private Dictionary<TowerType, TowerConfig> _defaultTowers = new Dictionary<TowerType, TowerConfig>();
        private Dictionary<TowerType, TowerConfig> _activeTowers = new Dictionary<TowerType, TowerConfig>();

        private Dictionary<EnemyType, EnemyConfig> _defaultEnemies = new Dictionary<EnemyType, EnemyConfig>();
        private Dictionary<EnemyType, EnemyConfig> _activeEnemies = new Dictionary<EnemyType, EnemyConfig>();

        private float _defaultTotalTowerPower = 1f;
        private float _defaultTotalTowerCost = 1f;

        public float CurrentTowerPowerRatio { get; private set; } = 1f;
        public float CurrentTowerCostRatio { get; private set; } = 1f;

        private void Awake()
        {
            Instance = this;
            InitializeDefaultBalances();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void InitializeDefaultBalances()
        {
            // === БАШНИ ===
            // Экономика башен (cost, upgradeCost) рассчитывается математически из боевых характеристик (DPS, Range, спецэффекты)
            // 1. Archer Tower (Пулеметная вышка)
            var archer = new TowerConfig
            {
                type = TowerType.Archer,
                towerName = "Стрелковая башня",
                description = "Базовая скорострельная башня. Наносит надежный точечный урон по быстрым и одиночным целям.",
                damage = 12f,
                attackCooldown = 0.6f,
                range = 3.2f,
                attackType = AttackType.SingleTarget,
                projectileSpeed = 14f
            };
            archer.RecalculateEconomyFromStats();
            archer.CaptureBaseline();

            // 2. Frost Tower (Ледяная башня)
            var frost = new TowerConfig
            {
                type = TowerType.Frost,
                towerName = "Ледяная башня",
                description = "Контролирует темп боя. Замедляет врагов на 50%, давая соседним башням вдвое больше времени на атаку.",
                damage = 6f,
                attackCooldown = 0.8f,
                range = 2.8f,
                attackType = AttackType.Slow,
                slowFactor = 0.5f,
                slowDuration = 2.5f,
                projectileSpeed = 12f
            };
            frost.RecalculateEconomyFromStats();
            frost.CaptureBaseline();

            // 3. Mortar Tower (Осадная мортира)
            var mortar = new TowerConfig
            {
                type = TowerType.Mortar,
                towerName = "Осадная мортира",
                description = "Тяжелая осадная пушка. Стреляет навесными ядрами с мощным уроном по площади (Splash AoE).",
                damage = 45f,
                attackCooldown = 2.2f,
                range = 4.5f,
                attackType = AttackType.AreaOfEffect,
                splashRadius = 1.6f,
                projectileSpeed = 7f
            };
            mortar.RecalculateEconomyFromStats();
            mortar.CaptureBaseline();

            _defaultTowers[TowerType.Archer] = archer;
            _defaultTowers[TowerType.Frost] = frost;
            _defaultTowers[TowerType.Mortar] = mortar;

            _activeTowers[TowerType.Archer] = archer.Clone();
            _activeTowers[TowerType.Frost] = frost.Clone();
            _activeTowers[TowerType.Mortar] = mortar.Clone();

            _defaultTotalTowerPower = archer.EffectivePower + frost.EffectivePower + mortar.EffectivePower;
            _defaultTotalTowerCost = archer.cost + frost.cost + mortar.cost;

            // === ВРАГИ ===
            // Экономика и урон по базе рассчитываются из главной характеристики (maxHealth) и скорости
            // 1. Grunt (Пехотинец)
            var grunt = new EnemyConfig
            {
                type = EnemyType.Grunt,
                enemyName = "Пехотинец",
                description = "Стандартный боец со сбалансированным здоровьем и средней скоростью перемещения.",
                maxHealth = 80f,
                moveSpeed = 1.5f,
                tintColor = new Color(0.95f, 0.25f, 0.25f),
                visualScale = 1.0f
            };
            grunt.RecalculateDerivedRewardAndDamage();
            grunt.CaptureBaseline();

            // 2. Scout (Скаут / Спринтер)
            var scout = new EnemyConfig
            {
                type = EnemyType.Scout,
                enemyName = "Скаут-спринтер",
                description = "Сверхбыстрый разведчик с малым запасом HP. Требует быстрой реакции или замедления ледяной башней.",
                maxHealth = 40f,
                moveSpeed = 3.0f,
                tintColor = new Color(1.0f, 0.85f, 0.15f),
                visualScale = 0.85f
            };
            scout.RecalculateDerivedRewardAndDamage();
            scout.CaptureBaseline();

            // 3. Armored Golem (Тяжелый голем / Танк)
            var golem = new EnemyConfig
            {
                type = EnemyType.Golem,
                enemyName = "Броневой Голем",
                description = "Тяжелый каменный танк с огромным запасом здоровья. Медлителен, но наносит 3 ед. урона базе.",
                maxHealth = 240f,
                moveSpeed = 0.8f,
                tintColor = new Color(0.6f, 0.35f, 0.85f),
                visualScale = 1.3f
            };
            golem.RecalculateDerivedRewardAndDamage();
            golem.CaptureBaseline();

            _defaultEnemies[EnemyType.Grunt] = grunt;
            _defaultEnemies[EnemyType.Scout] = scout;
            _defaultEnemies[EnemyType.Golem] = golem;

            _activeEnemies[EnemyType.Grunt] = grunt.Clone();
            _activeEnemies[EnemyType.Scout] = scout.Clone();
            _activeEnemies[EnemyType.Golem] = golem.Clone();
        }

        public TowerConfig GetTowerConfig(TowerType type)
        {
            if (_activeTowers.TryGetValue(type, out var config))
                return config;
            return null;
        }

        public EnemyConfig GetEnemyConfig(EnemyType type)
        {
            if (_activeEnemies.TryGetValue(type, out var config))
                return config;
            return null;
        }

        public void UpdateTowerConfig(TowerType type, TowerConfig newConfig)
        {
            if (_activeTowers.ContainsKey(type))
            {
                _activeTowers[type].CopyFrom(newConfig);
                OnTowerBalanceUpdated?.Invoke(type, _activeTowers[type]);
                RebalanceEnemiesAgainstTowers();
            }
        }

        /// <summary>
        /// Автоматически пересчитывает характеристики всех врагов при изменении баланса башен.
        /// </summary>
        private void RebalanceEnemiesAgainstTowers()
        {
            float currentPower = 0f;
            float currentCost = 0f;
            foreach (var kvp in _activeTowers)
            {
                currentPower += kvp.Value.EffectivePower;
                currentCost += kvp.Value.cost;
            }

            CurrentTowerPowerRatio = _defaultTotalTowerPower > 0.01f ? (currentPower / _defaultTotalTowerPower) : 1f;
            CurrentTowerCostRatio = _defaultTotalTowerCost > 0.01f ? (currentCost / _defaultTotalTowerCost) : 1f;

            foreach (var kvp in _defaultEnemies)
            {
                if (_activeEnemies.TryGetValue(kvp.Key, out EnemyConfig activeEnemy))
                {
                    activeEnemy.RebalanceAgainstTowers(kvp.Value, CurrentTowerPowerRatio, CurrentTowerCostRatio);
                    OnEnemyBalanceUpdated?.Invoke(kvp.Key, activeEnemy);
                }
            }
        }

        public void UpdateEnemyConfig(EnemyType type, EnemyConfig newConfig)
        {
            if (_activeEnemies.ContainsKey(type))
            {
                _activeEnemies[type].CopyFrom(newConfig);
                OnEnemyBalanceUpdated?.Invoke(type, _activeEnemies[type]);
            }
        }

        public void ResetToDefaults()
        {
            CurrentTowerPowerRatio = 1f;
            CurrentTowerCostRatio = 1f;

            foreach (var kvp in _defaultTowers)
            {
                _activeTowers[kvp.Key].CopyFrom(kvp.Value);
                OnTowerBalanceUpdated?.Invoke(kvp.Key, _activeTowers[kvp.Key]);
            }

            foreach (var kvp in _defaultEnemies)
            {
                _activeEnemies[kvp.Key].CopyFrom(kvp.Value);
                OnEnemyBalanceUpdated?.Invoke(kvp.Key, _activeEnemies[kvp.Key]);
            }

            OnBalanceResetToDefaults?.Invoke();
        }
    }
}
