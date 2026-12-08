using System;
using UnityEngine;

namespace TowerDefense.Data
{
    [Serializable]
    public class TowerConfig
    {
        public TowerType type;
        public string towerName;
        [TextArea] public string description;

        [Header("Основные характеристики (баланс)")]
        public int cost = 100;
        public float damage = 12f;
        public float attackCooldown = 0.6f;
        public float range = 3.2f;

        [Header("Тип атаки и спецспособности")]
        public AttackType attackType = AttackType.SingleTarget;
        [Range(0.1f, 0.9f)] public float slowFactor = 0.5f;     // Снижение скорости (0.5 = на 50%)
        public float slowDuration = 2.5f;                       // Длительность замедления
        public float splashRadius = 1.6f;                       // Радиус поражения для AoE
        public float projectileSpeed = 10f;

        [Header("Прокачка и продажа")]
        public int upgradeCost = 80;
        public float sellRefundRatio = 0.7f;                    // Возврат 70% от стоимости

        private const float ReferenceRange = 3.2f;
        private const float PathDistanceToTower = 1.0f;
        private const float CostCurveCoefficient = 0.25f;
        private const float SlowPowerWeight = 13.3f;
        private const float SplashPowerWeight = 0.136f;
        private const float UpgradeCostRatio = 0.77f;

        [NonSerialized] private int _baselineCost;
        [NonSerialized] private float _baselineDamage;
        [NonSerialized] private float _baselineCooldown;
        [NonSerialized] private float _baselineRange;
        [NonSerialized] private bool _hasBaseline;

        public float DPS => attackCooldown > 0.001f ? (damage / attackCooldown) : 0f;

        /// <summary>
        /// Сохраняет текущие параметры как эталон архетипа для стабильного масштабирования от главной характеристики (Cost).
        /// </summary>
        public void CaptureBaseline()
        {
            _baselineCost = cost;
            _baselineDamage = damage;
            _baselineCooldown = attackCooldown;
            _baselineRange = range;
            _hasBaseline = true;
        }

        /// <summary>
        /// Длина простреливаемого участка пути при расстоянии до дороги d = 1 кл: S = 2 * sqrt(R^2 - d^2).
        /// </summary>
        public float RoadCoverageLength => 2f * Mathf.Sqrt(Mathf.Max(0.25f, range * range - PathDistanceToTower * PathDistanceToTower));

        /// <summary>
        /// Нормированный коэффициент покрытия дальности относительно базовой башни (R = 3.2).
        /// </summary>
        public float RangeCoverageFactor
        {
            get
            {
                float refCoverage = 2f * Mathf.Sqrt(ReferenceRange * ReferenceRange - PathDistanceToTower * PathDistanceToTower);
                return Mathf.Pow(RoadCoverageLength / refCoverage, 0.35f);
            }
        }

        /// <summary>
        /// Эффективная боевая мощь башни с учетом DPS, дальности и спецэффектов (Slow / AoE).
        /// </summary>
        public float EffectivePower
        {
            get
            {
                float baseEffective = DPS;
                if (attackType == AttackType.Slow)
                {
                    baseEffective += SlowPowerWeight * (1f - slowFactor) * slowDuration;
                }
                else if (attackType == AttackType.AreaOfEffect)
                {
                    baseEffective *= 1f + SplashPowerWeight * splashRadius;
                }
                return baseEffective * RangeCoverageFactor;
            }
        }

        /// <summary>
        /// Пересчитывает экономику башни (Cost и UpgradeCost) из боевых характеристик:
        /// Cost = 0.25 * EffectivePower^2 (округление до 5), UpgradeCost = 77% от Cost (до 10).
        /// </summary>
        public void RecalculateEconomyFromStats()
        {
            float rawCost = CostCurveCoefficient * EffectivePower * EffectivePower;
            cost = Mathf.Max(10, Mathf.RoundToInt(rawCost / 5f) * 5);
            upgradeCost = CalculateUpgradeCost(cost);
        }

        /// <summary>
        /// Пересчитывает ВСЕ боевые и экономические характеристики башни из её главной характеристики (Cost):
        /// при росте бюджета уменьшается кулдаун, растёт дальность, пересчитываются урон и стоимость улучшения.
        /// </summary>
        public void RecalculateFromMainCost(int targetCost)
        {
            cost = Mathf.Max(10, targetCost);
            upgradeCost = CalculateUpgradeCost(cost);

            if (!_hasBaseline || _baselineCost <= 0)
            {
                RecalculateDamageFromCost(cost);
                return;
            }

            if (cost == _baselineCost)
            {
                damage = _baselineDamage;
                attackCooldown = _baselineCooldown;
                range = _baselineRange;
                return;
            }

            float powerRatio = Mathf.Sqrt((float)cost / _baselineCost);
            attackCooldown = Mathf.Clamp(Mathf.Round((_baselineCooldown / Mathf.Pow(powerRatio, 0.2f)) * 100f) / 100f, 0.15f, 5f);
            range = Mathf.Clamp(Mathf.Round((_baselineRange * Mathf.Pow(powerRatio, 0.15f)) * 10f) / 10f, 1.5f, 8f);
            RecalculateDamageFromCost(cost);
        }

        private void RecalculateDamageFromCost(int targetCost)
        {
            float targetPower = Mathf.Sqrt(targetCost / CostCurveCoefficient);
            float targetBaseEffective = targetPower / Mathf.Max(0.1f, RangeCoverageFactor);

            float targetDps;
            if (attackType == AttackType.Slow)
            {
                float slowBonus = SlowPowerWeight * (1f - slowFactor) * slowDuration;
                targetDps = Mathf.Max(1f, targetBaseEffective - slowBonus);
            }
            else if (attackType == AttackType.AreaOfEffect)
            {
                targetDps = targetBaseEffective / (1f + SplashPowerWeight * splashRadius);
            }
            else
            {
                targetDps = targetBaseEffective;
            }

            damage = Mathf.Max(1f, Mathf.Round(targetDps * Mathf.Max(0.05f, attackCooldown) * 10f) / 10f);
        }

        public static int CalculateUpgradeCost(int baseCost)
        {
            return Mathf.Max(10, Mathf.RoundToInt((baseCost * UpgradeCostRatio) / 10f) * 10);
        }

        public TowerConfig Clone()
        {
            return (TowerConfig)MemberwiseClone();
        }

        public void CopyFrom(TowerConfig source)
        {
            type = source.type;
            towerName = source.towerName;
            description = source.description;
            cost = source.cost;
            damage = source.damage;
            attackCooldown = source.attackCooldown;
            range = source.range;
            attackType = source.attackType;
            slowFactor = source.slowFactor;
            slowDuration = source.slowDuration;
            splashRadius = source.splashRadius;
            projectileSpeed = source.projectileSpeed;
            upgradeCost = source.upgradeCost;
            sellRefundRatio = source.sellRefundRatio;
            if (source._hasBaseline)
            {
                _baselineCost = source._baselineCost;
                _baselineDamage = source._baselineDamage;
                _baselineCooldown = source._baselineCooldown;
                _baselineRange = source._baselineRange;
                _hasBaseline = true;
            }
        }
    }
}
