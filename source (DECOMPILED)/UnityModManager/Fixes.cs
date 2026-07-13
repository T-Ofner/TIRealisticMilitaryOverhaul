using System;
using System.Reflection;
using HarmonyLib;

namespace UnityModManagerNet
{
	// Token: 0x02000009 RID: 9
	internal static class Fixes
	{
		// Token: 0x0600003F RID: 63 RVA: 0x00004774 File Offset: 0x00002974
		public static void Apply()
		{
			if (Environment.Version < new Version(4, 0))
			{
				Harmony harmony = new Harmony("UnityModManager");
				MethodInfo method = typeof(Assembly).GetMethod("GetTypes", BindingFlags.Instance | BindingFlags.Public, null, new Type[0], new ParameterModifier[0]);
				MethodInfo method2 = typeof(Fixes).GetMethod("Prefix_GetTypes", BindingFlags.Static | BindingFlags.NonPublic);
				harmony.Patch(method, new HarmonyMethod(method2), null, null, null);
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000047E9 File Offset: 0x000029E9
		private static bool Prefix_GetTypes(Assembly __instance, ref Type[] __result)
		{
			if (__instance.FullName.StartsWith("UnityModManager"))
			{
				__result = new Type[0];
				return false;
			}
			return true;
		}
	}
}
