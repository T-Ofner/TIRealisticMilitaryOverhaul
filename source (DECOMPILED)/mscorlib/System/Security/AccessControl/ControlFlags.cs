using System;

namespace System.Security.AccessControl
{
	// Token: 0x020005DD RID: 1501
	[Flags]
	public enum ControlFlags
	{
		// Token: 0x04002178 RID: 8568
		None = 0,
		// Token: 0x04002179 RID: 8569
		OwnerDefaulted = 1,
		// Token: 0x0400217A RID: 8570
		GroupDefaulted = 2,
		// Token: 0x0400217B RID: 8571
		DiscretionaryAclPresent = 4,
		// Token: 0x0400217C RID: 8572
		DiscretionaryAclDefaulted = 8,
		// Token: 0x0400217D RID: 8573
		SystemAclPresent = 16,
		// Token: 0x0400217E RID: 8574
		SystemAclDefaulted = 32,
		// Token: 0x0400217F RID: 8575
		DiscretionaryAclUntrusted = 64,
		// Token: 0x04002180 RID: 8576
		ServerSecurity = 128,
		// Token: 0x04002181 RID: 8577
		DiscretionaryAclAutoInheritRequired = 256,
		// Token: 0x04002182 RID: 8578
		SystemAclAutoInheritRequired = 512,
		// Token: 0x04002183 RID: 8579
		DiscretionaryAclAutoInherited = 1024,
		// Token: 0x04002184 RID: 8580
		SystemAclAutoInherited = 2048,
		// Token: 0x04002185 RID: 8581
		DiscretionaryAclProtected = 4096,
		// Token: 0x04002186 RID: 8582
		SystemAclProtected = 8192,
		// Token: 0x04002187 RID: 8583
		RMControlValid = 16384,
		// Token: 0x04002188 RID: 8584
		SelfRelative = 32768
	}
}
