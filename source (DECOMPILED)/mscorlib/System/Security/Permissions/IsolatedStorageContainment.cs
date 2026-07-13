using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x02000597 RID: 1431
	[ComVisible(true)]
	[Serializable]
	public enum IsolatedStorageContainment
	{
		// Token: 0x0400206A RID: 8298
		None,
		// Token: 0x0400206B RID: 8299
		DomainIsolationByUser = 16,
		// Token: 0x0400206C RID: 8300
		AssemblyIsolationByUser = 32,
		// Token: 0x0400206D RID: 8301
		DomainIsolationByRoamingUser = 80,
		// Token: 0x0400206E RID: 8302
		AssemblyIsolationByRoamingUser = 96,
		// Token: 0x0400206F RID: 8303
		AdministerIsolatedStorageByUser = 112,
		// Token: 0x04002070 RID: 8304
		UnrestrictedIsolatedStorage = 240,
		// Token: 0x04002071 RID: 8305
		ApplicationIsolationByUser = 21,
		// Token: 0x04002072 RID: 8306
		DomainIsolationByMachine = 48,
		// Token: 0x04002073 RID: 8307
		AssemblyIsolationByMachine = 64,
		// Token: 0x04002074 RID: 8308
		ApplicationIsolationByMachine = 69,
		// Token: 0x04002075 RID: 8309
		ApplicationIsolationByRoamingUser = 101
	}
}
