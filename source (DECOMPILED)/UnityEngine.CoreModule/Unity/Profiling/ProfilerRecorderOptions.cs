using System;

namespace Unity.Profiling
{
	// Token: 0x0200003C RID: 60
	[Flags]
	public enum ProfilerRecorderOptions
	{
		// Token: 0x040000F0 RID: 240
		None = 0,
		// Token: 0x040000F1 RID: 241
		StartImmediately = 1,
		// Token: 0x040000F2 RID: 242
		KeepAliveDuringDomainReload = 2,
		// Token: 0x040000F3 RID: 243
		CollectOnlyOnCurrentThread = 4,
		// Token: 0x040000F4 RID: 244
		WrapAroundWhenCapacityReached = 8,
		// Token: 0x040000F5 RID: 245
		SumAllSamplesInFrame = 16,
		// Token: 0x040000F6 RID: 246
		Default = 24
	}
}
