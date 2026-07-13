using System;
using System.Runtime.InteropServices;

namespace System.IO
{
	// Token: 0x020003D4 RID: 980
	[ComVisible(true)]
	[Serializable]
	public enum FileMode
	{
		// Token: 0x040017E1 RID: 6113
		CreateNew = 1,
		// Token: 0x040017E2 RID: 6114
		Create,
		// Token: 0x040017E3 RID: 6115
		Open,
		// Token: 0x040017E4 RID: 6116
		OpenOrCreate,
		// Token: 0x040017E5 RID: 6117
		Truncate,
		// Token: 0x040017E6 RID: 6118
		Append
	}
}
