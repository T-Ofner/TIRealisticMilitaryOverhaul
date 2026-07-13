using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using PavonisInteractive.TerraInvicta;

namespace RealisticMilitaryOverhaul
{
    internal static class LaserPhysics
    {
        private const double NanometresPerMetre = 1000000000.0;
        private const double CentimetresPerMetre = 100.0;
        private const double HardXRayUpperWavelength_nm = 1.0;
        private const double SoftXRayUpperWavelength_nm = 20.0;
        private const double AnchorUV_nm = 270.0;
        private const double AnchorVisible_nm = 540.0;
        private const double AnchorIR_nm = 1080.0;

        private sealed class AbsorptivityProfile
        {
            internal readonly double Infrared;
            internal readonly double Visible;
            internal readonly double Ultraviolet;

            internal AbsorptivityProfile(double infrared, double visible, double ultraviolet)
            {
                Infrared = infrared;
                Visible = visible;
                Ultraviolet = ultraviolet;
            }
        }

        internal sealed class ArmorHitContext
        {
            internal TIShipArmorTemplate Armor;
            internal float EffectiveArmorPoints = -1f;
            internal bool ArmorWasApplied;
        }

        private static readonly AbsorptivityProfile ReferenceProfile =
            new AbsorptivityProfile(0.35, 0.45, 0.65);
        private static readonly AbsorptivityProfile UnknownProfile =
            new AbsorptivityProfile(0.50, 0.60, 0.80);

        private static readonly Dictionary<string, AbsorptivityProfile> ArmorProfiles =
            new Dictionary<string, AbsorptivityProfile>(StringComparer.Ordinal)
            {
                { "SteelArmor", new AbsorptivityProfile(0.35, 0.45, 0.65) },
                { "TitaniumArmor", new AbsorptivityProfile(0.385, 0.48, 0.68) },
                { "SiliconCarbideArmor", new AbsorptivityProfile(0.45, 0.60, 0.85) },
                { "BoronCarbideArmor", new AbsorptivityProfile(0.70, 0.80, 0.92) },
                { "CompositeArmor", new AbsorptivityProfile(0.70, 0.80, 0.92) },
                { "FoamedMetalArmor", new AbsorptivityProfile(0.75, 0.82, 0.92) },
                { "NanotubeArmor", new AbsorptivityProfile(0.93, 0.96, 0.98) },
                { "AdamantaneArmor", new AbsorptivityProfile(0.25, 0.35, 0.75) },
                { "AlienAdamantaneArmor", new AbsorptivityProfile(0.25, 0.35, 0.75) },
                { "ExoticArmor", new AbsorptivityProfile(0.50, 0.60, 0.85) },
                { "AlienExoticArmor", new AbsorptivityProfile(0.50, 0.60, 0.85) },
                { "HybridArmor", new AbsorptivityProfile(0.50, 0.60, 0.85) }
            };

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
        private static readonly FieldInfo DamageRangeCacheField = typeof(TIBeamWeaponTemplate).GetField(
            "_damageMinRange",
            BindingFlags.Instance | BindingFlags.NonPublic);

        [ThreadStatic]
        private static ArmorHitContext currentArmorHit;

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
            double jitter_rad = Math.Max(
                0.0,
                laser.jitter_Rad * Main.Config.LaserJitterMultiplier);

            if (diameter_m <= 0.0 || wavelength_m <= 0.0 ||
                !IsFinite(diameter_m) || !IsFinite(wavelength_m))
                return false;

            double diffractionDiameter_rad =
                Main.Config.AiryDiameterCoefficient * beamQuality * wavelength_m / diameter_m;
            double jitterDiameter_rad = 2.0 * jitter_rad;
            angularDiameter_rad = Math.Sqrt(
                diffractionDiameter_rad * diffractionDiameter_rad +
                jitterDiameter_rad * jitterDiameter_rad);

            return angularDiameter_rad > 0.0 && IsFinite(angularDiameter_rad);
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
            if (!IsFinite(diameter_m))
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
            if (!IsFinite(range_km) || range_km <= 0.0)
                return double.NaN;
            if (Main.Config.MaximumOperationalRange_km > 0.0)
                range_km = Math.Min(range_km, Main.Config.MaximumOperationalRange_km);
            return range_km;
        }

        internal static bool IsHardXRay(TILaserWeaponTemplate laser)
        {
            double wavelength_nm = GetWavelength_nm(laser);
            return wavelength_nm > 0.0 && wavelength_nm <= HardXRayUpperWavelength_nm;
        }

        internal static double ReferenceEnergyCoupling(
            TILaserWeaponTemplate laser,
            double range_km,
            double incidentEnergy_MJ)
        {
            return EnergyCoupling(laser, null, range_km, incidentEnergy_MJ, ReferenceProfile);
        }

        internal static double MaterialEnergyCoupling(
            TILaserWeaponTemplate laser,
            TIShipArmorTemplate armor,
            double range_km,
            double incidentEnergy_MJ)
        {
            AbsorptivityProfile profile = ProfileForArmor(armor);
            return EnergyCoupling(laser, armor, range_km, incidentEnergy_MJ, profile);
        }

        internal static double CorrectReferenceCoupledDamagePoints(
            TILaserWeaponTemplate laser,
            TIShipArmorTemplate armor,
            double range_km,
            double referenceCoupledDamagePoints)
        {
            if (referenceCoupledDamagePoints <= 0.0)
                return 0.0;

            double referenceCoupledEnergy_MJ = referenceCoupledDamagePoints * 20.0;
            double incidentEnergy_MJ = RecoverIncidentEnergy_MJ(
                laser,
                range_km,
                referenceCoupledEnergy_MJ);
            if (!IsFinite(incidentEnergy_MJ) || incidentEnergy_MJ <= 0.0)
                return referenceCoupledDamagePoints;

            double materialCoupling = MaterialEnergyCoupling(
                laser,
                armor,
                range_km,
                incidentEnergy_MJ);
            if (!IsFinite(materialCoupling))
                return referenceCoupledDamagePoints;

            // The recovered incident value includes the game's +/-20% per-shot
            // variation. Material correction is therefore bounded by that finite,
            // randomized incident pulse rather than by a ratio evaluated at a
            // different fluence.
            return Clamp(
                incidentEnergy_MJ * materialCoupling / 20.0,
                0.0,
                incidentEnergy_MJ / 20.0);
        }

        private static double RecoverIncidentEnergy_MJ(
            TILaserWeaponTemplate laser,
            double range_km,
            double referenceCoupledEnergy_MJ)
        {
            if (referenceCoupledEnergy_MJ <= 0.0)
                return 0.0;

            double low = referenceCoupledEnergy_MJ;
            double high = Math.Max(referenceCoupledEnergy_MJ * 2.0, 1.0);
            double coupledAtHigh = 0.0;
            for (int i = 0; i < 80; i++)
            {
                coupledAtHigh = high * ReferenceEnergyCoupling(laser, range_km, high);
                if (coupledAtHigh >= referenceCoupledEnergy_MJ || high >= 1e18)
                    break;
                high *= 2.0;
            }
            if (!IsFinite(coupledAtHigh) || coupledAtHigh < referenceCoupledEnergy_MJ)
                return double.NaN;

            for (int i = 0; i < 80; i++)
            {
                double middle = (low + high) * 0.5;
                double coupled = middle * ReferenceEnergyCoupling(laser, range_km, middle);
                if (coupled < referenceCoupledEnergy_MJ)
                    low = middle;
                else
                    high = middle;
            }
            return (low + high) * 0.5;
        }

        private static double EnergyCoupling(
            TILaserWeaponTemplate laser,
            TIShipArmorTemplate armor,
            double range_km,
            double incidentEnergy_MJ,
            AbsorptivityProfile profile)
        {
            double angularDiameter;
            if (!TryGetOptics(laser, out angularDiameter))
                return 1.0;

            double wavelength_nm = GetWavelength_nm(laser);
            if (wavelength_nm <= 0.0 || !IsFinite(wavelength_nm))
                return 1.0;

            if (wavelength_nm <= HardXRayUpperWavelength_nm)
            {
                return ClampAbsorptivity(
                    Main.Config.HardXRayDamageCoupling * Main.Config.AbsorptivityScale);
            }

            if (wavelength_nm <= SoftXRayUpperWavelength_nm)
            {
                return ClampAbsorptivity(
                    Main.Config.SoftXRayAbsorptivity * Main.Config.AbsorptivityScale);
            }

            double coldAbsorptivity = InterpolateColdAbsorptivity(profile, wavelength_nm);
            double hotAbsorptivity = coldAbsorptivity +
                Main.Config.HotSurfaceAbsorptionEnhancement * (1.0 - coldAbsorptivity);

            double wavelengthPlasmaFactor = Math.Sqrt(Clamp(wavelength_nm / AnchorIR_nm, 0.0, 1.0));
            double asymptoticAbsorptivity = Math.Max(
                coldAbsorptivity,
                hotAbsorptivity *
                    (1.0 - Main.Config.MaximumPlasmaShieldingLoss * wavelengthPlasmaFactor));

            double spotArea_m2 = SpotArea_m2(laser, range_km);
            if (!IsFinite(spotArea_m2))
                return 1.0;
            double fluence_MJm2;
            if (spotArea_m2 <= 1e-18)
                fluence_MJm2 = double.PositiveInfinity;
            else
                fluence_MJm2 = Math.Max(0.0, incidentEnergy_MJ) / spotArea_m2;

            double response = double.IsPositiveInfinity(fluence_MJm2)
                ? 1.0
                : fluence_MJm2 /
                    (fluence_MJm2 + Main.Config.PlasmaHalfResponseFluence_MJm2);
            response = Clamp(response, 0.0, 1.0);

            double effective = coldAbsorptivity +
                (asymptoticAbsorptivity - coldAbsorptivity) * response;
            return ClampAbsorptivity(effective * Main.Config.AbsorptivityScale);
        }

        private static double InterpolateColdAbsorptivity(
            AbsorptivityProfile profile,
            double wavelength_nm)
        {
            if (wavelength_nm <= AnchorUV_nm)
                return profile.Ultraviolet;
            if (wavelength_nm <= AnchorVisible_nm)
            {
                double t = LogInterpolationPosition(wavelength_nm, AnchorUV_nm, AnchorVisible_nm);
                return Lerp(profile.Ultraviolet, profile.Visible, t);
            }
            if (wavelength_nm <= AnchorIR_nm)
            {
                double t = LogInterpolationPosition(wavelength_nm, AnchorVisible_nm, AnchorIR_nm);
                return Lerp(profile.Visible, profile.Infrared, t);
            }
            return profile.Infrared;
        }

        private static double LogInterpolationPosition(double value, double minimum, double maximum)
        {
            return Clamp(
                Math.Log(value / minimum) / Math.Log(maximum / minimum),
                0.0,
                1.0);
        }

        private static double Lerp(double from, double to, double position)
        {
            return from + (to - from) * position;
        }

        private static AbsorptivityProfile ProfileForArmor(TIShipArmorTemplate armor)
        {
            if (armor == null || string.IsNullOrEmpty(armor.dataName))
                return ReferenceProfile;

            AbsorptivityProfile profile;
            return ArmorProfiles.TryGetValue(armor.dataName, out profile)
                ? profile
                : UnknownProfile;
        }

        internal static double HardXRayTransmission(
            TIShipArmorTemplate armor,
            double pathArmorPoints)
        {
            if (armor == null || armor.xRayHalfValue_cm <= 0f || pathArmorPoints <= 0.0)
                return 1.0;

            double thickness_cm = armor.armor_section_thickness_m((float)pathArmorPoints) * 100.0;
            double halfValues = thickness_cm / armor.xRayHalfValue_cm;
            if (!IsFinite(halfValues) || halfValues <= 0.0)
                return 1.0;
            if (halfValues > 1024.0)
                return 0.0;
            return Clamp(Math.Pow(0.5, halfValues), 0.0, 1.0);
        }

        internal static float EffectiveArmorPoints(
            TILaserWeaponTemplate laser,
            float range_km,
            float baseArmorValue,
            float suppliedArmorEffectiveness)
        {
            double areaFactor;
            if (suppliedArmorEffectiveness >= 0f && IsFinite(suppliedArmorEffectiveness))
            {
                areaFactor = suppliedArmorEffectiveness;
            }
            else
            {
                double spotArea_m2 = SpotArea_m2(laser, range_km);
                if (!IsFinite(spotArea_m2))
                    return float.NaN;
                areaFactor = spotArea_m2 / Main.Config.ArmorReferenceArea_m2;
            }

            double result = Math.Max(0.0, baseArmorValue) * Math.Max(0.0, areaFactor);
            if (!IsFinite(result))
                return float.NaN;
            return result >= float.MaxValue ? float.MaxValue : (float)result;
        }

        internal static ArmorHitContext PushArmorHit(TIShipArmorTemplate armor)
        {
            ArmorHitContext previous = currentArmorHit;
            currentArmorHit = new ArmorHitContext { Armor = armor };
            return previous;
        }

        internal static ArmorHitContext CurrentArmorHit
        {
            get { return currentArmorHit; }
        }

        internal static void RecordEffectiveArmor(float effectiveArmorPoints)
        {
            if (currentArmorHit == null)
                return;
            currentArmorHit.EffectiveArmorPoints = effectiveArmorPoints;
            currentArmorHit.ArmorWasApplied = true;
        }

        internal static void RestoreArmorHit(ArmorHitContext previous)
        {
            currentArmorHit = previous;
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
                    if (!IsFinite(operationalRange))
                    {
                        invalid++;
                        continue;
                    }

                    if (Main.Config.MaximumOperationalRange_km > 0.0 &&
                        physicalRange > Main.Config.MaximumOperationalRange_km)
                        capped++;

                    laser.targetingRange_km = WholeKilometreRange(operationalRange);
                    ClearDamageRangeCache(laser);
                    changed++;
                }

                if (changed > 0)
                {
                    Main.Logger.Log("Laser ranges recalculated for " + changed +
                        " templates as whole kilometres (" + capped +
                        " operationally capped, " + invalid + " invalid/fallback)." );
                }
            }
            catch (Exception exception)
            {
                Main.Logger.Log("Laser range application deferred: " + exception.Message);
            }
        }

        internal static void RestoreTemplateRanges()
        {
            foreach (KeyValuePair<TILaserWeaponTemplate, float> pair in OriginalRanges)
            {
                if (pair.Key != null)
                {
                    pair.Key.targetingRange_km = pair.Value;
                    ClearDamageRangeCache(pair.Key);
                }
            }
            OriginalRanges.Clear();
        }

        internal static void ForgetTemplateRanges()
        {
            OriginalRanges.Clear();
            RawWavelengths_nm.Clear();
            rawJsonRead = false;
        }

        internal static double GetWavelength_nm(TILaserWeaponTemplate laser)
        {
            if (laser == null)
                return double.NaN;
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

        private static void ClearDamageRangeCache(TILaserWeaponTemplate laser)
        {
            if (DamageRangeCacheField == null || laser == null)
                return;
            IDictionary cache = DamageRangeCacheField.GetValue(laser) as IDictionary;
            if (cache != null)
                cache.Clear();
        }

        private static float WholeKilometreRange(double positiveRange_km)
        {
            double floored = Math.Floor(positiveRange_km);
            if (floored <= 0.0)
                return 0f;
            if (floored >= float.MaxValue)
                return float.MaxValue;

            float value = (float)floored;
            if ((double)value > floored)
            {
                byte[] bytes = BitConverter.GetBytes(value);
                int bits = BitConverter.ToInt32(bytes, 0) - 1;
                value = BitConverter.ToSingle(BitConverter.GetBytes(bits), 0);
            }
            return value;
        }

        private static double ClampAbsorptivity(double value)
        {
            return Clamp(
                value,
                Main.Config.MinimumAbsorptivity,
                Main.Config.MaximumAbsorptivity);
        }

        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        internal static double Clamp(double value, double minimum, double maximum)
        {
            return Math.Max(minimum, Math.Min(maximum, value));
        }
    }
}
