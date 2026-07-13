using System;
using System.Runtime.InteropServices;

namespace System.IO
{
	// Token: 0x020003D6 RID: 982
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum FileShare
	{
		// Token: 0x040017F0 RID: 6128
		None = 0,
		// Token: 0x040017F1 RID: 6129
		Read = 1,
		// Token: 0x040017F2 RID: 6130
		Write = 2,
		// Token: 0x040017F3 RID: 6131
		ReadWrite = 3,
		// Token: 0x040017F4 RID: 6132
		Delete = 4,
		// Token: 0x040017F5 RID: 6133
		Inheritable = 16
	}
}
