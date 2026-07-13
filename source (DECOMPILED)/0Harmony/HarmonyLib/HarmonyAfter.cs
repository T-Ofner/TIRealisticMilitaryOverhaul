using System;

namespace HarmonyLib
{
	// Token: 0x02000052 RID: 82
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
	public class HarmonyAfter : HarmonyAttribute
	{
		// Token: 0x06000184 RID: 388 RVA: 0x0000B820 File Offset: 0x00009A20
		public HarmonyAfter(params string[] after)
		{
			this.info.after = after;
		}
	}
}
