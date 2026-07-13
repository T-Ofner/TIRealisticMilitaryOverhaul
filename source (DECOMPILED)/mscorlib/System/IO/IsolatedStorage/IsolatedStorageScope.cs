using System;
using System.Runtime.InteropServices;

namespace System.IO.IsolatedStorage
{
	// Token: 0x020003EF RID: 1007
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum IsolatedStorageScope
	{
		// Token: 0x04001869 RID: 6249
		None = 0,
		// Token: 0x0400186A RID: 6250
		User = 1,
		// Token: 0x0400186B RID: 6251
		Domain = 2,
		// Token: 0x0400186C RID: 6252
		Assembly = 4,
		// Token: 0x0400186D RID: 6253
		Roaming = 8,
		// Token: 0x0400186E RID: 6254
		Machine = 16,
		// Token: 0x0400186F RID: 6255
		Application = 32
	}
}
