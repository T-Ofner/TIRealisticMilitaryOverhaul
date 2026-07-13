using System;
using System.Reflection;
using HarmonyLib;
using UnityModManagerNet;

namespace RealisticMilitaryOverhaul
{
    public static class Main
    {
        public const string HarmonyId = "com.realisticti.militaryoverhaul";

        internal static Settings Config;
        internal static UnityModManager.ModEntry.ModLogger Logger;
        internal static string ModPath;
        internal static bool Enabled;

        private static Harmony harmony;
        private static bool settingsDirty;

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            Logger = modEntry.Logger;
            ModPath = modEntry.Path;
            Config = Settings.Load<Settings>(modEntry);
            if (Config == null)
                Config = new Settings();
            Config.Normalize();

            modEntry.OnToggle = OnToggle;
            modEntry.OnGUI = OnGUI;
            modEntry.OnHideGUI = OnHideGUI;
            modEntry.OnSaveGUI = OnSaveGUI;

            harmony = new Harmony(HarmonyId);
            InstallPatches();
            Enabled = true;

            Logger.Log("Realistic Military Overhaul 0.2.1 loaded. Economy baseline: $" +
                Config.BillionsPerIP.ToString("0.###") +
                "B/IP; ranges use a " + Config.TargetSpotDiameter_m.ToString("0.###") +
                " m spot and are stored as whole kilometres.");

            LaserPhysics.TryApplyTemplateRanges(false);
            return true;
        }

        internal static void MarkSettingsDirty()
        {
            settingsDirty = true;
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            Config.Draw(modEntry);
        }

        private static void OnHideGUI(UnityModManager.ModEntry modEntry)
        {
            if (settingsDirty)
                ApplyAndSaveSettings(modEntry);
        }

        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            if (value == Enabled)
                return true;

            if (value)
            {
                InstallPatches();
                Enabled = true;
                Config.Normalize();
                if (Config.EnableLaserOverhaul)
                    LaserPhysics.TryApplyTemplateRanges(false);
            }
            else
            {
                Config.Normalize();
                Config.Save(modEntry);
                settingsDirty = false;
                LaserPhysics.RestoreTemplateRanges();
                harmony.UnpatchAll(HarmonyId);
                Enabled = false;
            }

            return true;
        }

        private static void InstallPatches()
        {
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }

        private static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            ApplyAndSaveSettings(modEntry);
        }

        private static void ApplyAndSaveSettings(UnityModManager.ModEntry modEntry)
        {
            Config.Normalize();
            Config.Save(modEntry);
            settingsDirty = false;

            if (!Enabled)
                return;

            if (Config.EnableLaserOverhaul)
                LaserPhysics.TryApplyTemplateRanges(false);
            else
                LaserPhysics.RestoreTemplateRanges();

            Logger.Log("Settings saved. Damage/material settings apply immediately; " +
                "optics and range changes take full effect in the next battle or after a reload.");
        }
    }
}
