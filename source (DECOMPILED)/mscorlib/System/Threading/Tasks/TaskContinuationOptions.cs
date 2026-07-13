using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000505 RID: 1285
	[Flags]
	[Serializable]
	public enum TaskContinuationOptions
	{
		// Token: 0x04001ED1 RID: 7889
		None = 0,
		// Token: 0x04001ED2 RID: 7890
		PreferFairness = 1,
		// Token: 0x04001ED3 RID: 7891
		LongRunning = 2,
		// Token: 0x04001ED4 RID: 7892
		AttachedToParent = 4,
		// Token: 0x04001ED5 RID: 7893
		DenyChildAttach = 8,
		// Token: 0x04001ED6 RID: 7894
		HideScheduler = 16,
		// Token: 0x04001ED7 RID: 7895
		LazyCancellation = 32,
		// Token: 0x04001ED8 RID: 7896
		RunContinuationsAsynchronously = 64,
		// Token: 0x04001ED9 RID: 7897
		NotOnRanToCompletion = 65536,
		// Token: 0x04001EDA RID: 7898
		NotOnFaulted = 131072,
		// Token: 0x04001EDB RID: 7899
		NotOnCanceled = 262144,
		// Token: 0x04001EDC RID: 7900
		OnlyOnRanToCompletion = 393216,
		// Token: 0x04001EDD RID: 7901
		OnlyOnFaulted = 327680,
		// Token: 0x04001EDE RID: 7902
		OnlyOnCanceled = 196608,
		// Token: 0x04001EDF RID: 7903
		ExecuteSynchronously = 524288
	}
}
