using System;

namespace System.Threading.Tasks
{
	// Token: 0x020004F5 RID: 1269
	public enum TaskStatus
	{
		// Token: 0x04001E6F RID: 7791
		Created,
		// Token: 0x04001E70 RID: 7792
		WaitingForActivation,
		// Token: 0x04001E71 RID: 7793
		WaitingToRun,
		// Token: 0x04001E72 RID: 7794
		Running,
		// Token: 0x04001E73 RID: 7795
		WaitingForChildrenToComplete,
		// Token: 0x04001E74 RID: 7796
		RanToCompletion,
		// Token: 0x04001E75 RID: 7797
		Canceled,
		// Token: 0x04001E76 RID: 7798
		Faulted
	}
}
