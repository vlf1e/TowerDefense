using System;
using UnityEngine;

namespace TowerDefense.Data
{
    [Serializable]
    public class EnemyConfig
    {
        public EnemyType type;
        public string enemyName;
        [TextArea] public string description;

        [Header("Основные характеристики (баланс)")]
        public float maxHealth = 80f;
        public float moveSpeed = 1.5f;
        public int goldReward = 20;
        public int baseDamage = 1;

        [Header("Визуал")]
        public Color tintColor = Color.white;
        public float visualScale = 1.0f;

        private const float ReferenceSpeed = 1.5f;
        private const float ReferenceHealthForBaseDamage = 80f;
        private const float GoldThreatFactor = 0.25f;

        [NonSerialized] private float _baselineHealth;
        [NonSerialized] private float _baselineSpeed;
        [NonSerialized] private bool _hasBaseline;

        /// <summary>
        /// Интегральный индекс угрозы врага: сочетает запас здоровья и скорость прорыва к базе.
        /// </summary>
        public float ThreatScore => maxHealth * Mathf.Sqrt(Mathf.Max(0.1f, moveSpeed) / ReferenceSpeed);

        public void CaptureBaseline()
        {
            _baselineHealth = maxHealth;
            _baselineSpeed = moveSpeed;
            _hasBaseline = true;
        }

        /// <summary>
        /// Пересчитывает остальные характеристики врага (скорость, награду, урон по базе)
        /// из его главной характеристики — MaxHealth.
        /// </summary>
        public void RecalculateFromMainHealth(float newMaxHealth)
        {
            maxHealth = Mathf.Max(5f, Mathf.Round(newMaxHealth));

            if (_hasBaseline && _baselineHealth > 0.1f)
            {
                float massRatio = _baselineHealth / maxHealth;
                moveSpeed = Mathf.Clamp(Mathf.Round((_baselineSpeed * Mathf.Pow(massRatio, 0.35f)) * 10f) / 10f, 0.3f, 6.0f);
            }

            RecalculateDerivedRewardAndDamage();
        }

        /// <summary>
        /// Пересчитывает награду и урон базе при изменении скорости/здоровья.
        /// </summary>
        public void RecalculateDerivedRewardAndDamage()
        {
            goldReward = Mathf.Max(5, Mathf.RoundToInt((GoldThreatFactor * ThreatScore) / 5f) * 5);
            baseDamage = Mathf.Clamp(Mathf.RoundToInt(maxHealth / ReferenceHealthForBaseDamage), 1, 5);
        }

        /// <summary>
        /// Балансирует характеристики врага под суммарную мощь и стоимость башен на поле.
        /// </summary>
        public void RebalanceAgainstTowers(EnemyConfig defaultConfig, float towerPowerRatio, float towerCostRatio)
        {
            if (defaultConfig == null) return;

            float clampedPower = Mathf.Clamp(towerPowerRatio, 0.25f, 10f);
            float clampedCost = Mathf.Clamp(towerCostRatio, 0.25f, 20f);

            maxHealth = Mathf.Max(5f, Mathf.Round(defaultConfig.maxHealth * clampedPower));
            moveSpeed = Mathf.Clamp(Mathf.Round((defaultConfig.moveSpeed * Mathf.Pow(clampedPower, 0.15f)) * 10f) / 10f, 0.3f, 6.0f);
            goldReward = Mathf.Max(5, Mathf.RoundToInt((defaultConfig.goldReward * Mathf.Sqrt(clampedCost)) / 5f) * 5);
            baseDamage = Mathf.Clamp(Mathf.RoundToInt(maxHealth / ReferenceHealthForBaseDamage), 1, 5);
        }

        public EnemyConfig Clone()
        {
            return (EnemyConfig)MemberwiseClone();
        }

        public void CopyFrom(EnemyConfig source)
        {
            type = source.type;
            enemyName = source.enemyName;
            description = source.description;
            maxHealth = source.maxHealth;
            moveSpeed = source.moveSpeed;
            goldReward = source.goldReward;
            baseDamage = source.baseDamage;
            tintColor = source.tintColor;
            visualScale = source.visualScale;
            if (source._hasBaseline)
            {
                _baselineHealth = source._baselineHealth;
                _baselineSpeed = source._baselineSpeed;
                _hasBaseline = true;
            }
        }
    }
}
