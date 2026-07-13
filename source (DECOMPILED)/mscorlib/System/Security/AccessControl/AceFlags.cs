using System;

namespace System.Security.AccessControl
{
	// Token: 0x020005C9 RID: 1481
	[Flags]
	public enum AceFlags : byte
	{
		// Token: 0x04002129 RID: 8489
		None = 0,
		// Token: 0x0400212A RID: 8490
		ObjectInherit = 1,
		// Token: 0x0400212B RID: 8491
		ContainerInherit = 2,
		// Token: 0x0400212C RID: 8492
		NoPropagateInherit = 4,
		// Token: 0x0400212D RID: 8493
		InheritOnly = 8,
		// Token: 0x0400212E RID: 8494
		InheritanceFlags = 15,
		// Token: 0x0400212F RID: 8495
		Inherited = 16,
		// Token: 0x04002130 RID: 8496
		SuccessfulAccess = 64,
		// Token: 0x04002131 RID: 8497
		FailedAccess = 128,
		// Token: 0x04002132 RID: 8498
		AuditFlags = 192
	}
}
