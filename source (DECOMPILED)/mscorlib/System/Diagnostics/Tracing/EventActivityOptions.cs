using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AF7 RID: 2807
	[Flags]
	public enum EventActivityOptions
	{
		// Token: 0x0400322E RID: 12846
		None = 0,
		// Token: 0x0400322F RID: 12847
		Disable = 2,
		// Token: 0x04003230 RID: 12848
		Recursive = 4,
		// Token: 0x04003231 RID: 12849
		Detachable = 8
	}
}
