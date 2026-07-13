using System;

namespace Unity.Profiling
{
	// Token: 0x02000039 RID: 57
	[Flags]
	public enum ProfilerCounterOptions : ushort
	{
		// Token: 0x040000E9 RID: 233
		None = 0,
		// Token: 0x040000EA RID: 234
		FlushOnEndOfFrame = 2,
		// Token: 0x040000EB RID: 235
		ResetToZeroOnFlush = 4
	}
}
