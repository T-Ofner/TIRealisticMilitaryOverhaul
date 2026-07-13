using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x0200058D RID: 1421
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum FileIOPermissionAccess
	{
		// Token: 0x04002039 RID: 8249
		NoAccess = 0,
		// Token: 0x0400203A RID: 8250
		Read = 1,
		// Token: 0x0400203B RID: 8251
		Write = 2,
		// Token: 0x0400203C RID: 8252
		Append = 4,
		// Token: 0x0400203D RID: 8253
		PathDiscovery = 8,
		// Token: 0x0400203E RID: 8254
		AllAccess = 15
	}
}
