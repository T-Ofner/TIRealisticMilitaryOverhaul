using System;

namespace System.Runtime
{
	// Token: 0x020006B6 RID: 1718
	[Serializable]
	public enum GCLatencyMode
	{
		// Token: 0x04002679 RID: 9849
		Batch,
		// Token: 0x0400267A RID: 9850
		Interactive,
		// Token: 0x0400267B RID: 9851
		LowLatency,
		// Token: 0x0400267C RID: 9852
		SustainedLowLatency,
		// Token: 0x0400267D RID: 9853
		NoGCRegion
	}
}
