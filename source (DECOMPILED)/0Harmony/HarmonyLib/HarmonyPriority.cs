using System;

namespace HarmonyLib
{
	// Token: 0x02000050 RID: 80
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
	public class HarmonyPriority : HarmonyAttribute
	{
		// Token: 0x06000182 RID: 386 RVA: 0x0000B7F8 File Offset: 0x000099F8
		public HarmonyPriority(int priority)
		{
			this.info.priority = priority;
		}
	}
}
