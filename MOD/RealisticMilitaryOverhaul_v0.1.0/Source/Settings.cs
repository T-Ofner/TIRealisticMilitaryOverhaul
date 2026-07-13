using System;
using UnityModManagerNet;

namespace RealisticMilitaryOverhaul
{
    public sealed class Settings : UnityModManager.ModSettings
    {
        // Big Country Economy Rework defaults.
        public bool EnableEconomyOverhaul = true;
        public bool EnableExtendedEconomyPriorities = true;
        public float IPPowerMultiplier = 1.0f;
        public double BillionsPerIP = 100.0;
        public float EmissionsMultiplier = 0.5f;
        public double InfrastructureRegionMultiplier = 1.5;
        public double WelfareScaler = 0.15;

        // Laser optics and bounded energy-deposition model.
        public bool EnableLaserOverhaul = true;
        public double TargetSpotDiameter_m = 1.0;
        public double AiryDiameterCoefficient = 2.44;
        public double MaximumOperationalRange_km = 0.0;
        public double MaximumConcentrationGain = 16.0;
        public double HotSurfaceAbsorption = 0.70;
        public double MaximumPlasmaShieldingLoss = 0.30;
        public double MinimumArmorMaterialMultiplier = 0.50;
        public double MaximumArmorMaterialMultiplier = 1.35;

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }

        public void Normalize()
        {
            if (IPPowerMultiplier <= 0f || float.IsNaN(IPPowerMultiplier) || float.IsInfinity(IPPowerMultiplier))
                IPPowerMultiplier = 1f;
            if (BillionsPerIP <= 0.0 || double.IsNaN(BillionsPerIP) || double.IsInfinity(BillionsPerIP))
                BillionsPerIP = 100.0;
            if (!IsFinite(EmissionsMultiplier))
                EmissionsMultiplier = 0.5f;
            EmissionsMultiplier = Clamp(EmissionsMultiplier, 0f, 10f);
            if (InfrastructureRegionMultiplier <= 0.0 || double.IsNaN(InfrastructureRegionMultiplier) || double.IsInfinity(InfrastructureRegionMultiplier))
                InfrastructureRegionMultiplier = 1.5;
            if (!IsFinite(WelfareScaler))
                WelfareScaler = 0.15;
            WelfareScaler = Clamp(WelfareScaler, 0.0, 10.0);

            if (!IsFinite(TargetSpotDiameter_m))
                TargetSpotDiameter_m = 1.0;
            TargetSpotDiameter_m = Clamp(TargetSpotDiameter_m, 0.01, 100.0);
            if (!IsFinite(AiryDiameterCoefficient))
                AiryDiameterCoefficient = 2.44;
            AiryDiameterCoefficient = Clamp(AiryDiameterCoefficient, 0.01, 10.0);
            if (MaximumOperationalRange_km < 0.0 || double.IsNaN(MaximumOperationalRange_km) || double.IsInfinity(MaximumOperationalRange_km))
                MaximumOperationalRange_km = 0.0;
            if (!IsFinite(MaximumConcentrationGain))
                MaximumConcentrationGain = 16.0;
            MaximumConcentrationGain = Clamp(MaximumConcentrationGain, 1.0, 1000000.0);
            if (!IsFinite(HotSurfaceAbsorption))
                HotSurfaceAbsorption = 0.70;
            HotSurfaceAbsorption = Clamp(HotSurfaceAbsorption, 0.0, 1.0);
            if (!IsFinite(MaximumPlasmaShieldingLoss))
                MaximumPlasmaShieldingLoss = 0.30;
            double monotonicPlasmaLimit = 0.95;
            if (MaximumConcentrationGain > 1.0)
            {
                double inverseGain = 1.0 / MaximumConcentrationGain;
                monotonicPlasmaLimit = (1.0 - inverseGain) / (2.0 - inverseGain);
            }
            MaximumPlasmaShieldingLoss = Clamp(
                MaximumPlasmaShieldingLoss,
                0.0,
                Math.Min(0.95, monotonicPlasmaLimit));
            if (!IsFinite(MinimumArmorMaterialMultiplier))
                MinimumArmorMaterialMultiplier = 0.50;
            MinimumArmorMaterialMultiplier = Clamp(MinimumArmorMaterialMultiplier, 0.05, 10.0);
            if (!IsFinite(MaximumArmorMaterialMultiplier))
                MaximumArmorMaterialMultiplier = 1.35;
            MaximumArmorMaterialMultiplier = Clamp(MaximumArmorMaterialMultiplier, MinimumArmorMaterialMultiplier, 10.0);
        }

        private static float Clamp(float value, float minimum, float maximum)
        {
            return Math.Max(minimum, Math.Min(maximum, value));
        }

        private static double Clamp(double value, double minimum, double maximum)
        {
            return Math.Max(minimum, Math.Min(maximum, value));
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }
    }
}
