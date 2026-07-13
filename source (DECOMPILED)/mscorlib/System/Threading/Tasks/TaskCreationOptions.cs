using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000503 RID: 1283
	[Flags]
	[Serializable]
	public enum TaskCreationOptions
	{
		// Token: 0x04001EBF RID: 7871
		None = 0,
		// Token: 0x04001EC0 RID: 7872
		PreferFairness = 1,
		// Token: 0x04001EC1 RID: 7873
		LongRunning = 2,
		// Token: 0x04001EC2 RID: 7874
		AttachedToParent = 4,
		// Token: 0x04001EC3 RID: 7875
		DenyChildAttach = 8,
		// Token: 0x04001EC4 RID: 7876
		HideScheduler = 16,
		// Token: 0x04001EC5 RID: 7877
		RunContinuationsAsynchronously = 64
	}
}
