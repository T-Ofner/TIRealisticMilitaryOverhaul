using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000504 RID: 1284
	[Flags]
	[Serializable]
	internal enum InternalTaskOptions
	{
		// Token: 0x04001EC7 RID: 7879
		None = 0,
		// Token: 0x04001EC8 RID: 7880
		InternalOptionsMask = 65280,
		// Token: 0x04001EC9 RID: 7881
		ChildReplica = 256,
		// Token: 0x04001ECA RID: 7882
		ContinuationTask = 512,
		// Token: 0x04001ECB RID: 7883
		PromiseTask = 1024,
		// Token: 0x04001ECC RID: 7884
		SelfReplicating = 2048,
		// Token: 0x04001ECD RID: 7885
		LazyCancellation = 4096,
		// Token: 0x04001ECE RID: 7886
		QueuedByRuntime = 8192,
		// Token: 0x04001ECF RID: 7887
		DoNotDispose = 16384
	}
}
