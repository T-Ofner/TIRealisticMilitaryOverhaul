using System;

namespace Unity.Jobs.LowLevel.Unsafe
{
	// Token: 0x0200005B RID: 91
	public struct JobRanges
	{
		// Token: 0x04000147 RID: 327
		internal int BatchSize;

		// Token: 0x04000148 RID: 328
		internal int NumJobs;

		// Token: 0x04000149 RID: 329
		public int TotalIterationCount;

		// Token: 0x0400014A RID: 330
		internal int NumPhases;

		// Token: 0x0400014B RID: 331
		internal IntPtr StartEndIndex;

		// Token: 0x0400014C RID: 332
		internal IntPtr PhaseData;
	}
}
