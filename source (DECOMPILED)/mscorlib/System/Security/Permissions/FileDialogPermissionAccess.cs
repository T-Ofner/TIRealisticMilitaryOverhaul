using System;
using System.Runtime.InteropServices;

namespace System.Security.Permissions
{
	// Token: 0x0200058A RID: 1418
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum FileDialogPermissionAccess
	{
		// Token: 0x04002028 RID: 8232
		None = 0,
		// Token: 0x04002029 RID: 8233
		Open = 1,
		// Token: 0x0400202A RID: 8234
		Save = 2,
		// Token: 0x0400202B RID: 8235
		OpenSave = 3
	}
}
