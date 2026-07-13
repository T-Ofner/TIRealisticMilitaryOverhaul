using System;

namespace HarmonyLib
{
	// Token: 0x0200004B RID: 75
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public class HarmonyPatchCategory : HarmonyAttribute
	{
		// Token: 0x06000158 RID: 344 RVA: 0x0000B36F File Offset: 0x0000956F
		public HarmonyPatchCategory(string category)
		{
			this.info.category = category;
		}
	}
}
