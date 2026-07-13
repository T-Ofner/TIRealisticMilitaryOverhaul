using System;

namespace Unity.Profiling.LowLevel
{
	// Token: 0x02000042 RID: 66
	[Flags]
	public enum MarkerFlags : ushort
	{
		// Token: 0x04000105 RID: 261
		Default = 0,
		// Token: 0x04000106 RID: 262
		Script = 2,
		// Token: 0x04000107 RID: 263
		ScriptInvoke = 32,
		// Token: 0x04000108 RID: 264
		ScriptDeepProfiler = 64,
		// Token: 0x04000109 RID: 265
		AvailabilityEditor = 4,
		// Token: 0x0400010A RID: 266
		Warning = 16,
		// Token: 0x0400010B RID: 267
		Counter = 128
	}
}
