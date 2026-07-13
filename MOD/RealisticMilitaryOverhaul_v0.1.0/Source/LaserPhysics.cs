using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using PavonisInteractive.TerraInvicta;

namespace RealisticMilitaryOverhaul
{
    internal static class LaserPhysics
    {
        private const double NanometresPerMetre = 1000000000.0;
        private const double CentimetresPerMetre = 100.0;
        private const double SteelVolumetricAblation_MJm3 = 7850.0 * 6.8;

        private static readonly Dictionary<TILaserWeaponTemplate, float> OriginalRanges =
            new Dictionary<TILaserWeaponTemplate, float>();
        private static readonly Dictionary<string, double> RawWavelengths_nm =
            new Dictionary<string, double>(StringComparer.Ordinal);
        private static readonly Regex DataNamePattern = new Regex(
            "\\\"dataName\\\"\\s*:\\s*\\\"([^\\\"]+)\\\"",
            RegexOptions.CultureInvariant);
        private static readonly Regex WavelengthPattern = new Regex(
            "\\\"wavelength_nm\\\"\\s*:\\s*([-+]?(?:\\d+(?:\\.\\d*)?|\\.\\d+)(?:[eE][-+]?\\d+)?)",
            RegexOptions.CultureInvariant);

        private static bool rawJsonRead;

        internal static bool TryGetOptics(TILaserWeaponTemplate laser, out double angularDiameter_rad)
        {
            angularDiameter_rad = 0.0;
            if (laser == null)
                return false;

            double radius_m = laser.mirrorRadius_cm / CentimetresPerMetre;
            double diameter_m = 2.0 * radius_m;
            double wavelength_nm = GetWavelength_nm(laser);
            double wavelength_m = wavelength_nm / NanometresPerMetre;
            double beamQuality = Math.Max(1.0, laser.beam_quality);
            double jitter_rad = Math.Max(0.0, laser.jitter_Rad);

            if (diameter_m <= 0.0 || wavelength_m <= 0.0 ||
                double.IsNaN(diameter_m) || double.IsNaN(wavelength_m) ||
                double.IsInfinity(diameter_m) || double.IsInfinity(wavelength_m))
                return false;

            double diffractionDiameter_rad =
                Main.Config.AiryDiameterCoefficient * beamQuality * wavelength_m / diameter_m;
            double jitterDiameter_rad = 2.0 * jitter_rad;
            angularDiameter_rad = Math.Sqrt(
                diffractionDiameter_rad * diffractionDiameter_rad +
                jitterDiameter_rad * jitterDiameter_rad);

            return angularDiameter_rad > 0.0 &&
                   !double.IsNaN(angularDiameter_rad) &&
                   !double.IsInfinity(angularDiameter_rad);
        }

        internal static double SpotDiameter_m(TILaserWeaponTemplate laser, double range_km)
        {
            double angularDiameter_rad;
            if (!TryGetOptics(laser, out angularDiameter_rad))
                return double.NaN;
            return Math.Max(0.0, range_km) * 1000.0 * angularDiameter_rad;
        }

        internal static double SpotArea_m2(TILaserWeaponTemplate laser, double range_km)
        {
            double diameter_m = SpotDiameter_m(laser, range_km);
            if (double.IsNaN(diameter_m))
                return double.NaN;
            return Math.PI * diameter_m * diameter_m / 4.0;
        }

        internal static double PhysicalOneMetreRange_km(TILaserWeaponTemplate laser)
        {
            double angularDiameter_rad;
            if (!TryGetOptics(laser, out angularDiameter_rad))
                return double.NaN;
            return Main.Config.TargetSpotDiameter_m / (1000.0 * angularDiameter_rad);
        }

        internal static double OperationalRange_km(TILaserWeaponTemplate laser)
        {
            double range_km = PhysicalOneMetreRange_km(laser);
            if (double.IsNaN(range_km) || double.IsInfinity(range_km) || range_km <= 0.0)
                return double.NaN;
            if (Main.Config.MaximumOperationalRange_km > 0.0)
                range_km = Math.Min(range_km, Main.Config.MaximumOperationalRange_km);
            return range_km;
        }

        // Smooth energy-deposition response. At a 1 m spot this deposits 1/Gmax of
        // the coupled pulse into the most stressed patch. It approaches, but never
        // exceeds, the coupled pulse energy as the spot shrinks.
        internal static double DepositionResponse(TILaserWeaponTemplate laser, double range_km)
        {
            double spotDiameter_m = SpotDiameter_m(laser, range_km);
            if (double.IsNaN(spotDiameter_m))
                return double.NaN;
            if (spotDiameter_m <= 1e-12)
                return 1.0;

            double ratio = Main.Config.TargetSpotDiameter_m / spotDiameter_m;
            double rawGain = ratio * ratio;
            double maximumGain = Main.Config.MaximumConcentrationGain;
            double denominator = maximumGain + rawGain - 1.0;
            if (denominator <= 0.0)
                return 0.0;
            return Clamp(rawGain / denominator, 0.0, 1.0);
        }

        internal static double DamageScale(TILaserWeaponTemplate laser, double range_km)
        {
            double response = DepositionResponse(laser, range_km);
            if (double.IsNaN(response))
                return 1.0;
            return Clamp(response * UsefulCoupling(laser, range_km), 0.0, 1.0);
        }

        internal static double DamageScaleForTarget(
            TILaserWeaponTemplate laser,
            double range_km,
            double targetCrossSection_m2)
        {
            double response = DepositionResponse(laser, range_km);
            if (double.IsNaN(response))
                return 1.0;
            double spotArea_m2 = SpotArea_m2(laser, range_km);
            if (double.IsNaN(spotArea_m2) || spotArea_m2 <= 0.0 || targetCrossSection_m2 <= 0.0)
                return DamageScale(laser, range_km);

            double interceptedFraction = spotArea_m2 > targetCrossSection_m2
                ? Clamp(targetCrossSection_m2 / spotArea_m2, 0.0, 1.0)
                : 1.0;
            if (interceptedFraction <= 0.0)
                return 0.0;

            // The original method has already multiplied energy by interceptedFraction.
            // Apply only the additional localization still required to reach the bounded
            // deposition response. This makes the combined fraction min(intercepted,F),
            // avoiding an unphysical R^-4 double dilution on small targets.
            double localizationRelativeToIntercept = Math.Min(1.0, response / interceptedFraction);
            return Clamp(
                localizationRelativeToIntercept * UsefulCoupling(laser, range_km),
                0.0,
                1.0);
        }

        private static double UsefulCoupling(TILaserWeaponTemplate laser, double range_km)
        {
            double response = DepositionResponse(laser, range_km);
            if (double.IsNaN(response))
                return 1.0;
            double maximumGain = Main.Config.MaximumConcentrationGain;
            double responseAtOneMetre = 1.0 / maximumGain;
            double plasmaActivation = 0.0;
            if (responseAtOneMetre < 1.0)
            {
                plasmaActivation = Clamp(
                    (response - responseAtOneMetre) / (1.0 - responseAtOneMetre),
                    0.0,
                    1.0);
            }

            double usefulCoupling = Main.Config.HotSurfaceAbsorption *
                (1.0 - Main.Config.MaximumPlasmaShieldingLoss * plasmaActivation);
            return Clamp(usefulCoupling, 0.0, 1.0);
        }

        internal static float ChippingFraction(TILaserWeaponTemplate laser, float range_km)
        {
            double response = DepositionResponse(laser, range_km);
            return double.IsNaN(response)
                ? float.NaN
                : (float)Clamp(0.25 * response, 0.0, 0.25);
        }

        internal static float ArmorMaterialMultiplier(TIShipArmorTemplate armor)
        {
            if (armor == null)
                return 1f;

            double volumetricAblation = armor.density_kgm3 * armor.heatofVaporization_MJkg;
            if (volumetricAblation <= 0.0 || double.IsNaN(volumetricAblation) || double.IsInfinity(volumetricAblation))
                return 1f;

            double multiplier = Math.Sqrt(SteelVolumetricAblation_MJm3 / volumetricAblation);
            multiplier = Clamp(
                multiplier,
                Main.Config.MinimumArmorMaterialMultiplier,
                Main.Config.MaximumArmorMaterialMultiplier);
            return (float)multiplier;
        }

        internal static void TryApplyTemplateRanges(bool resetOriginals)
        {
            if (!Main.Enabled || !Main.Config.EnableLaserOverhaul)
                return;

            try
            {
                ReadRawWavelengths(resetOriginals);
                if (resetOriginals)
                    OriginalRanges.Clear();

                int changed = 0;
                int capped = 0;
                int invalid = 0;
                foreach (TILaserWeaponTemplate laser in TemplateManager.IterateByClass<TILaserWeaponTemplate>(true))
                {
                    if (laser == null)
                        continue;
                    if (!OriginalRanges.ContainsKey(laser))
                        OriginalRanges.Add(laser, laser.targetingRange_km);

                    double physicalRange = PhysicalOneMetreRange_km(laser);
                    double operationalRange = OperationalRange_km(laser);
                    if (double.IsNaN(operationalRange))
                    {
                        invalid++;
                        continue;
                    }

                    if (Main.Config.MaximumOperationalRange_km > 0.0 &&
                        physicalRange > Main.Config.MaximumOperationalRange_km)
                        capped++;

                    laser.targetingRange_km = ConservativeFloat(operationalRange);
                    changed++;
                }

                if (changed > 0)
                {
                    Main.Logger.Log("Laser ranges recalculated for " + changed +
                        " templates (" + capped + " operationally capped, " + invalid + " invalid/fallback)." );
                }
            }
            catch (Exception exception)
            {
                // UMM normally loads before templates. A late call may run before the
                // TemplateManager singleton exists; the Initialize postfix will retry.
                Main.Logger.Log("Laser range application deferred: " + exception.Message);
            }
        }

        internal static void RestoreTemplateRanges()
        {
            foreach (KeyValuePair<TILaserWeaponTemplate, float> pair in OriginalRanges)
            {
                if (pair.Key != null)
                    pair.Key.targetingRange_km = pair.Value;
            }
            OriginalRanges.Clear();
        }

        internal static void ForgetTemplateRanges()
        {
            OriginalRanges.Clear();
            RawWavelengths_nm.Clear();
            rawJsonRead = false;
        }

        private static double GetWavelength_nm(TILaserWeaponTemplate laser)
        {
            if (laser.wavelength_nm > 0)
                return laser.wavelength_nm;

            ReadRawWavelengths(false);
            double rawValue;
            if (laser.dataName != null && RawWavelengths_nm.TryGetValue(laser.dataName, out rawValue))
                return rawValue;
            return laser.wavelength_nm;
        }

        private static void ReadRawWavelengths(bool force)
        {
            if (rawJsonRead && !force)
                return;

            rawJsonRead = true;
            RawWavelengths_nm.Clear();

            string enabledModsTemplatePath = Path.GetFullPath(Path.Combine(
                Main.ModPath,
                Path.Combine("..\\..\\..", "TerraInvicta_Data\\StreamingAssets\\Templates\\TILaserWeaponTemplate.json")));
            string directModsTemplatePath = Path.GetFullPath(Path.Combine(
                Main.ModPath,
                Path.Combine("..\\..", "TerraInvicta_Data\\StreamingAssets\\Templates\\TILaserWeaponTemplate.json")));
            string bundledTemplatePath = Path.Combine(
                Main.ModPath,
                Path.Combine("Manual JSON", "TILaserWeaponTemplate.json"));

            string path = File.Exists(enabledModsTemplatePath)
                ? enabledModsTemplatePath
                : (File.Exists(directModsTemplatePath) ? directModsTemplatePath : bundledTemplatePath);
            if (!File.Exists(path))
                return;

            string dataName = null;
            foreach (string line in File.ReadLines(path))
            {
                Match nameMatch = DataNamePattern.Match(line);
                if (nameMatch.Success)
                {
                    dataName = nameMatch.Groups[1].Value;
                    continue;
                }

                if (string.IsNullOrEmpty(dataName))
                    continue;

                Match wavelengthMatch = WavelengthPattern.Match(line);
                if (!wavelengthMatch.Success)
                    continue;

                double wavelength;
                if (double.TryParse(
                        wavelengthMatch.Groups[1].Value,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out wavelength) && wavelength > 0.0)
                {
                    RawWavelengths_nm[dataName] = wavelength;
                }
            }
        }

        private static double Clamp(double value, double minimum, double maximum)
        {
            return Math.Max(minimum, Math.Min(maximum, value));
        }

        private static float ConservativeFloat(double positiveValue)
        {
            float value = (float)positiveValue;
            if (value > 0f && (double)value > positiveValue)
            {
                byte[] bytes = BitConverter.GetBytes(value);
                int bits = BitConverter.ToInt32(bytes, 0) - 1;
                value = BitConverter.ToSingle(BitConverter.GetBytes(bits), 0);
            }
            return value;
        }
    }
}
