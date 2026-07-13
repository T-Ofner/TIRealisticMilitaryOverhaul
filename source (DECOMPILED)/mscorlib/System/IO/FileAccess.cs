using System;
using System.Runtime.InteropServices;

namespace System.IO
{
	// Token: 0x020003D2 RID: 978
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum FileAccess
	{
		// Token: 0x040017CC RID: 6092
		Read = 1,
		// Token: 0x040017CD RID: 6093
		Write = 2,
		// Token: 0x040017CE RID: 6094
		ReadWrite = 3
	}
}
