using System;

namespace System.Security.AccessControl
{
	// Token: 0x020005E0 RID: 1504
	[Flags]
	public enum CryptoKeyRights
	{
		// Token: 0x0400218A RID: 8586
		ReadData = 1,
		// Token: 0x0400218B RID: 8587
		WriteData = 2,
		// Token: 0x0400218C RID: 8588
		ReadExtendedAttributes = 8,
		// Token: 0x0400218D RID: 8589
		WriteExtendedAttributes = 16,
		// Token: 0x0400218E RID: 8590
		ReadAttributes = 128,
		// Token: 0x0400218F RID: 8591
		WriteAttributes = 256,
		// Token: 0x04002190 RID: 8592
		Delete = 65536,
		// Token: 0x04002191 RID: 8593
		ReadPermissions = 131072,
		// Token: 0x04002192 RID: 8594
		ChangePermissions = 262144,
		// Token: 0x04002193 RID: 8595
		TakeOwnership = 524288,
		// Token: 0x04002194 RID: 8596
		Synchronize = 1048576,
		// Token: 0x04002195 RID: 8597
		FullControl = 2032027,
		// Token: 0x04002196 RID: 8598
		GenericAll = 268435456,
		// Token: 0x04002197 RID: 8599
		GenericExecute = 536870912,
		// Token: 0x04002198 RID: 8600
		GenericWrite = 1073741824,
		// Token: 0x04002199 RID: 8601
		GenericRead = -2147483648
	}
}
