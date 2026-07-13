using System;

namespace HarmonyLib
{
	// Token: 0x02000051 RID: 81
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
	public class HarmonyBefore : HarmonyAttribute
	{
		// Token: 0x06000183 RID: 387 RVA: 0x0000B80C File Offset: 0x00009A0C
		public HarmonyBefore(params string[] before)
		{
			this.info.before = before;
		}
	}
}
