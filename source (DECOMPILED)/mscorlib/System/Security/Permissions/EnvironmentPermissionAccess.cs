using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x02000587 RID: 1415
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum EnvironmentPermissionAccess
	{
		// Token: 0x0400201F RID: 8223
		NoAccess = 0,
		// Token: 0x04002020 RID: 8224
		Read = 1,
		// Token: 0x04002021 RID: 8225
		Write = 2,
		// Token: 0x04002022 RID: 8226
		AllAccess = 3
	}
}
