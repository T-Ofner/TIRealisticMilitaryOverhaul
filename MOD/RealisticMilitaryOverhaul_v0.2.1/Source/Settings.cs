using System;
using UnityModManagerNet;

namespace RealisticMilitaryOverhaul
{
    public sealed class Settings : UnityModManager.ModSettings, IDrawable
    {
        [DrawHeader("Economy")]
        [Draw("Enable economy overhaul", DrawType.Toggle,
            Tooltip = "Enables the $/IP economy-score replacement.")]
        public bool EnableEconomyOverhaul = true;

        [Draw("Enable extended economy priorities", DrawType.Toggle,
            Tooltip = "Enables the additional Economy, Welfare, Military, Spoils, emissions, infrastructure, and inequality changes.")]
        public bool EnableExtendedEconomyPriorities = true;

        [Draw("IP power multiplier", DrawType.Field, Min = 0.01, Max = 10.0, Precision = 4)]
        public float IPPowerMultiplier = 1.0f;

        [Draw("Billions of dollars per IP", DrawType.Field, Min = 1.0, Max = 10000.0, Precision = 3)]
        public double BillionsPerIP = 100.0;

        [Draw("Economy emissions multiplier", DrawType.Field, Min = 0.0, Max = 10.0, Precision = 4)]
        public float EmissionsMultiplier = 0.5f;

        [Draw("Infrastructure region multiplier", DrawType.Field, Min = 0.01, Max = 100.0, Precision = 4)]
        public double InfrastructureRegionMultiplier = 1.5;

        [Draw("Welfare scaler", DrawType.Field, Min = 0.0, Max = 10.0, Precision = 4)]
        public double WelfareScaler = 0.15;

        [DrawHeader("Laser optics")]
        [Draw("Enable laser overhaul", DrawType.Toggle,
            Tooltip = "Enables dynamic range, full-hit energy accounting, material absorption, local armor penetration, and armor erosion.")]
        public bool EnableLaserOverhaul = true;

        [Draw("Maximum spot diameter at targeting range (m)", DrawType.Field,
            Min = 0.01, Max = 100.0, Precision = 4,
            VisibleOn = "EnableLaserOverhaul|True")]
        public double TargetSpotDiameter_m = 1.0;

        [Draw("Airy-disc diameter coefficient", DrawType.Field,
            Min = 0.01, Max = 10.0, Precision = 5,
            VisibleOn = "EnableLaserOverhaul|True")]
        public double AiryDiameterCoefficient = 2.44;

        [Draw("Pointing-jitter multiplier", DrawType.Field,
            Min = 0.0, Max = 10.0, Precision = 6,
            VisibleOn = "EnableLaserOverhaul|True",
            Tooltip = "Scales jitter_Rad from the laser template. 1 uses the stated pointing stability; 0 is the ideal diffraction-only limit.")]
        public double LaserJitterMultiplier = 1.0;

        [Draw("Maximum operational range (km; 0 disables cap)", DrawType.Field,
            Min = 0.0, Max = 1000000000.0, Precision = 0,
            VisibleOn = "EnableLaserOverhaul|True",
            Tooltip = "The optical range is floored to a whole kilometre. A positive value adds an upper gameplay/engine cap.")]
        public double MaximumOperationalRange_km = 0.0;

        [DrawHeader("Laser interaction with armor")]
        [Draw("Global absorptivity scale", DrawType.Field,
            Min = 0.1, Max = 3.0, Precision = 4,
            VisibleOn = "EnableLaserOverhaul|True")]
        public double AbsorptivityScale = 1.0;

        [Draw("Minimum effective absorptivity", DrawType.Field,
            Min = 0.0, Max = 1.0, Precision = 4,
            VisibleOn = "EnableLaserOverhaul|True")]
        public double MinimumAbsorptivity = 0.02;

        [Draw("Maximum effective absorptivity", DrawType.Field,
            Min = 0.0, Max = 1.0, Precision = 4,
            VisibleOn = "EnableLaserOverhaul|True")]
        public double MaximumAbsorptivity = 0.995;

        [Draw("Hot-surface absorption enhancement", DrawType.Field,
            Min = 0.0, Max = 1.0, Precision = 4,
            VisibleOn = "EnableLaserOverhaul|True",
            Tooltip = "Fraction of the remaining cold-surface reflectivity recovered by roughening, melting, and keyhole trapping at high fluence.")]
        public double HotSurfaceAbsorptionEnhancement = 0.75;

        [Draw("Plasma shielding limit", DrawType.Field,
            Min = 0.0, Max = 0.95, Precision = 4,
            VisibleOn = "EnableLaserOverhaul|True",
            Tooltip = "Limits the hot-surface absorption enhancement at high fluence. It never lowers coupling below the cold-surface value.")]
        public double MaximumPlasmaShieldingLoss = 0.30;

        [Draw("Half-response fluence (MJ/m2)", DrawType.Field,
            Min = 0.000000001, Max = 1000000000.0, Precision = 9,
            VisibleOn = "EnableLaserOverhaul|True",
            Tooltip = "Fluence at which hot-surface and plasma behavior reaches half of its asymptotic response.")]
        public double PlasmaHalfResponseFluence_MJm2 = 0.10;

        [Draw("Soft-X-ray/EUV absorptivity", DrawType.Field,
            Min = 0.0, Max = 1.0, Precision = 4,
            VisibleOn = "EnableLaserOverhaul|True")]
        public double SoftXRayAbsorptivity = 0.98;

        [Draw("Hard-X-ray harmful-energy coupling", DrawType.Field,
            Min = 0.0, Max = 1.0, Precision = 4,
            VisibleOn = "EnableLaserOverhaul|True",
            Tooltip = "Fraction of hard-X-ray pulse energy retained as armor heating plus transmitted internal radiation.")]
        public double HardXRayDamageCoupling = 0.98;

        [Draw("Armor reference patch area (m2)", DrawType.Field,
            Min = 0.000001, Max = 10.0, Precision = 6,
            VisibleOn = "EnableLaserOverhaul|True",
            Tooltip = "The game's armor system defines one point as 20 MJ over 0.005 m2. Change only for deliberate balance experiments.")]
        public double ArmorReferenceArea_m2 = 0.005;

        [Draw("Persistent armor erosion scale", DrawType.Field,
            Min = 0.0, Max = 10.0, Precision = 4,
            VisibleOn = "EnableLaserOverhaul|True",
            Tooltip = "Scales physical armor volume removed by energy stopped in an intact armor column.")]
        public double ArmorErosionScale = 1.0;

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }

        public void OnChange()
        {
            // DrawFields writes values immediately. Keep inexpensive scalar safety
            // validation live while deferring template/range recalculation until the
            // user saves or closes the options panel.
            Normalize();
            Main.MarkSettingsDirty();
        }

        public void Normalize()
        {
            if (IPPowerMultiplier <= 0f || !IsFinite(IPPowerMultiplier))
                IPPowerMultiplier = 1f;
            IPPowerMultiplier = Clamp(IPPowerMultiplier, 0.01f, 10f);

            if (BillionsPerIP <= 0.0 || !IsFinite(BillionsPerIP))
                BillionsPerIP = 100.0;
            BillionsPerIP = Clamp(BillionsPerIP, 1.0, 10000.0);

            if (!IsFinite(EmissionsMultiplier))
                EmissionsMultiplier = 0.5f;
            EmissionsMultiplier = Clamp(EmissionsMultiplier, 0f, 10f);

            if (InfrastructureRegionMultiplier <= 0.0 || !IsFinite(InfrastructureRegionMultiplier))
                InfrastructureRegionMultiplier = 1.5;
            InfrastructureRegionMultiplier = Clamp(InfrastructureRegionMultiplier, 0.01, 100.0);

            if (!IsFinite(WelfareScaler))
                WelfareScaler = 0.15;
            WelfareScaler = Clamp(WelfareScaler, 0.0, 10.0);

            if (!IsFinite(TargetSpotDiameter_m))
                TargetSpotDiameter_m = 1.0;
            TargetSpotDiameter_m = Clamp(TargetSpotDiameter_m, 0.01, 100.0);

            if (!IsFinite(AiryDiameterCoefficient))
                AiryDiameterCoefficient = 2.44;
            AiryDiameterCoefficient = Clamp(AiryDiameterCoefficient, 0.01, 10.0);

            if (!IsFinite(LaserJitterMultiplier))
                LaserJitterMultiplier = 1.0;
            LaserJitterMultiplier = Clamp(LaserJitterMultiplier, 0.0, 10.0);

            if (MaximumOperationalRange_km < 0.0 || !IsFinite(MaximumOperationalRange_km))
                MaximumOperationalRange_km = 0.0;
            MaximumOperationalRange_km = Clamp(MaximumOperationalRange_km, 0.0, 1000000000.0);

            if (!IsFinite(AbsorptivityScale))
                AbsorptivityScale = 1.0;
            AbsorptivityScale = Clamp(AbsorptivityScale, 0.1, 3.0);

            if (!IsFinite(MinimumAbsorptivity))
                MinimumAbsorptivity = 0.02;
            MinimumAbsorptivity = Clamp(MinimumAbsorptivity, 0.0, 1.0);

            if (!IsFinite(MaximumAbsorptivity))
                MaximumAbsorptivity = 0.995;
            MaximumAbsorptivity = Clamp(MaximumAbsorptivity, MinimumAbsorptivity, 1.0);

            if (!IsFinite(HotSurfaceAbsorptionEnhancement))
                HotSurfaceAbsorptionEnhancement = 0.75;
            HotSurfaceAbsorptionEnhancement = Clamp(HotSurfaceAbsorptionEnhancement, 0.0, 1.0);

            if (!IsFinite(MaximumPlasmaShieldingLoss))
                MaximumPlasmaShieldingLoss = 0.30;
            MaximumPlasmaShieldingLoss = Clamp(MaximumPlasmaShieldingLoss, 0.0, 0.95);

            if (PlasmaHalfResponseFluence_MJm2 <= 0.0 || !IsFinite(PlasmaHalfResponseFluence_MJm2))
                PlasmaHalfResponseFluence_MJm2 = 0.10;
            PlasmaHalfResponseFluence_MJm2 = Clamp(
                PlasmaHalfResponseFluence_MJm2,
                0.000000001,
                1000000000.0);

            if (!IsFinite(SoftXRayAbsorptivity))
                SoftXRayAbsorptivity = 0.98;
            SoftXRayAbsorptivity = Clamp(SoftXRayAbsorptivity, 0.0, 1.0);

            if (!IsFinite(HardXRayDamageCoupling))
                HardXRayDamageCoupling = 0.98;
            HardXRayDamageCoupling = Clamp(HardXRayDamageCoupling, 0.0, 1.0);

            if (ArmorReferenceArea_m2 <= 0.0 || !IsFinite(ArmorReferenceArea_m2))
                ArmorReferenceArea_m2 = 0.005;
            ArmorReferenceArea_m2 = Clamp(ArmorReferenceArea_m2, 0.000001, 10.0);

            if (!IsFinite(ArmorErosionScale))
                ArmorErosionScale = 1.0;
            ArmorErosionScale = Clamp(ArmorErosionScale, 0.0, 10.0);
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
