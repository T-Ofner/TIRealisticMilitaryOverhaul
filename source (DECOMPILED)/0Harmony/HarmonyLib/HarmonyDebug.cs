using System;

namespace HarmonyLib
{
	// Token: 0x02000053 RID: 83
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
	public class HarmonyDebug : HarmonyAttribute
	{
		// Token: 0x06000185 RID: 389 RVA: 0x0000B834 File Offset: 0x00009A34
		public HarmonyDebug()
		{
			this.info.debug = new bool?(true);
		}
	}
}
