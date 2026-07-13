using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000B00 RID: 2816
	[Flags]
	public enum EventSourceSettings
	{
		// Token: 0x04003260 RID: 12896
		Default = 0,
		// Token: 0x04003261 RID: 12897
		ThrowOnEventWriteErrors = 1,
		// Token: 0x04003262 RID: 12898
		EtwManifestEventFormat = 4,
		// Token: 0x04003263 RID: 12899
		EtwSelfDescribingEventFormat = 8
	}
}
