using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005B3 RID: 1459
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum SecurityPermissionFlag
	{
		// Token: 0x040020DD RID: 8413
		NoFlags = 0,
		// Token: 0x040020DE RID: 8414
		Assertion = 1,
		// Token: 0x040020DF RID: 8415
		UnmanagedCode = 2,
		// Token: 0x040020E0 RID: 8416
		SkipVerification = 4,
		// Token: 0x040020E1 RID: 8417
		Execution = 8,
		// Token: 0x040020E2 RID: 8418
		ControlThread = 16,
		// Token: 0x040020E3 RID: 8419
		ControlEvidence = 32,
		// Token: 0x040020E4 RID: 8420
		ControlPolicy = 64,
		// Token: 0x040020E5 RID: 8421
		SerializationFormatter = 128,
		// Token: 0x040020E6 RID: 8422
		ControlDomainPolicy = 256,
		// Token: 0x040020E7 RID: 8423
		ControlPrincipal = 512,
		// Token: 0x040020E8 RID: 8424
		ControlAppDomain = 1024,
		// Token: 0x040020E9 RID: 8425
		RemotingConfiguration = 2048,
		// Token: 0x040020EA RID: 8426
		Infrastructure = 4096,
		// Token: 0x040020EB RID: 8427
		BindingRedirects = 8192,
		// Token: 0x040020EC RID: 8428
		AllFlags = 16383
	}
}
