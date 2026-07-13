using System;

namespace Unity.Jobs.LowLevel.Unsafe
{
	// Token: 0x0200005D RID: 93
	[Obsolete("Reflection data is now universal between job types. The parameter can be removed.", false)]
	public enum JobType
	{
		// Token: 0x04000153 RID: 339
		Single,
		// Token: 0x04000154 RID: 340
		ParallelFor
	}
}
