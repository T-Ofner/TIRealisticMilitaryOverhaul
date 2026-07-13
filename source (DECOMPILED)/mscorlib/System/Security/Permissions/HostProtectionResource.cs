using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x02000593 RID: 1427
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum HostProtectionResource
	{
		// Token: 0x0400204C RID: 8268
		None = 0,
		// Token: 0x0400204D RID: 8269
		Synchronization = 1,
		// Token: 0x0400204E RID: 8270
		SharedState = 2,
		// Token: 0x0400204F RID: 8271
		ExternalProcessMgmt = 4,
		// Token: 0x04002050 RID: 8272
		SelfAffectingProcessMgmt = 8,
		// Token: 0x04002051 RID: 8273
		ExternalThreading = 16,
		// Token: 0x04002052 RID: 8274
		SelfAffectingThreading = 32,
		// Token: 0x04002053 RID: 8275
		SecurityInfrastructure = 64,
		// Token: 0x04002054 RID: 8276
		UI = 128,
		// Token: 0x04002055 RID: 8277
		MayLeakOnAbort = 256,
		// Token: 0x04002056 RID: 8278
		All = 511
	}
}
