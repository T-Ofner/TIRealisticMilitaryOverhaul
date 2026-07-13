using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x020005AD RID: 1453
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum RegistryPermissionAccess
	{
		// Token: 0x040020C3 RID: 8387
		NoAccess = 0,
		// Token: 0x040020C4 RID: 8388
		Read = 1,
		// Token: 0x040020C5 RID: 8389
		Write = 2,
		// Token: 0x040020C6 RID: 8390
		Create = 4,
		// Token: 0x040020C7 RID: 8391
		AllAccess = 7
	}
}
