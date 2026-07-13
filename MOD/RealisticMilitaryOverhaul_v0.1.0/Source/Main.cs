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

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            Logger = modEntry.Logger;
            ModPath = modEntry.Path;
            Config = Settings.Load<Settings>(modEntry);
            if (Config == null)
                Config = new Settings();
            Config.Normalize();

            modEntry.OnToggle = OnToggle;
            modEntry.OnSaveGUI = OnSaveGUI;

            harmony = new Harmony(HarmonyId);
            InstallPatches();
            Enabled = true;

            Logger.Log("Realistic Military Overhaul loaded. Economy baseline: $" +
                Config.BillionsPerIP.ToString("0.###") + "B/IP; laser Airy diameter coefficient: " +
                Config.AiryDiameterCoefficient.ToString("0.###") + ".");

            LaserPhysics.TryApplyTemplateRanges(false);
            return true;
        }

        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            if (value == Enabled)
                return true;

            if (value)
            {
                InstallPatches();
                Enabled = true;
                LaserPhysics.TryApplyTemplateRanges(false);
            }
            else
            {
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
            Config.Normalize();
            Config.Save(modEntry);
        }
    }
}
