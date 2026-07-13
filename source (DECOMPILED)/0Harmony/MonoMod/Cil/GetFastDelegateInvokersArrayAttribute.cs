using System;

namespace MonoMod.Cil
{
	// Token: 0x020007FD RID: 2045
	[AttributeUsage(AttributeTargets.Method)]
	internal sealed class GetFastDelegateInvokersArrayAttribute : Attribute
	{
		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x060026C5 RID: 9925 RVA: 0x00086ECD File Offset: 0x000850CD
		public int MaxParams { get; }

		// Token: 0x060026C6 RID: 9926 RVA: 0x00086ED5 File Offset: 0x000850D5
		public GetFastDelegateInvokersArrayAttribute(int maxParams)
		{
			this.MaxParams = maxParams;
		}
	}
}
