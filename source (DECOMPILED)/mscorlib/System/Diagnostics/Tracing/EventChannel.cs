using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000B1C RID: 2844
	[FriendAccessAllowed]
	public enum EventChannel : byte
	{
		// Token: 0x040032F1 RID: 13041
		None,
		// Token: 0x040032F2 RID: 13042
		Admin = 16,
		// Token: 0x040032F3 RID: 13043
		Operational,
		// Token: 0x040032F4 RID: 13044
		Analytic,
		// Token: 0x040032F5 RID: 13045
		Debug
	}
}
