using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005A1 RID: 1441
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum KeyContainerPermissionFlags
	{
		// Token: 0x04002090 RID: 8336
		NoFlags = 0,
		// Token: 0x04002091 RID: 8337
		Create = 1,
		// Token: 0x04002092 RID: 8338
		Open = 2,
		// Token: 0x04002093 RID: 8339
		Delete = 4,
		// Token: 0x04002094 RID: 8340
		Import = 16,
		// Token: 0x04002095 RID: 8341
		Export = 32,
		// Token: 0x04002096 RID: 8342
		Sign = 256,
		// Token: 0x04002097 RID: 8343
		Decrypt = 512,
		// Token: 0x04002098 RID: 8344
		ViewAcl = 4096,
		// Token: 0x04002099 RID: 8345
		ChangeAcl = 8192,
		// Token: 0x0400209A RID: 8346
		AllFlags = 13111
	}
}
