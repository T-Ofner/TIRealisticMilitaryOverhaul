using System;
using System.Runtime.InteropServices;

namespace System.IO
{
	// Token: 0x020003D5 RID: 981
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum FileOptions
	{
		// Token: 0x040017E8 RID: 6120
		None = 0,
		// Token: 0x040017E9 RID: 6121
		Encrypted = 16384,
		// Token: 0x040017EA RID: 6122
		DeleteOnClose = 67108864,
		// Token: 0x040017EB RID: 6123
		SequentialScan = 134217728,
		// Token: 0x040017EC RID: 6124
		RandomAccess = 268435456,
		// Token: 0x040017ED RID: 6125
		Asynchronous = 1073741824,
		// Token: 0x040017EE RID: 6126
		WriteThrough = -2147483648
	}
}
