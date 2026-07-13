using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200064B RID: 1611
	[ComVisible(true)]
	[Serializable]
	public enum CipherMode
	{
		// Token: 0x040023DA RID: 9178
		CBC = 1,
		// Token: 0x040023DB RID: 9179
		ECB,
		// Token: 0x040023DC RID: 9180
		OFB,
		// Token: 0x040023DD RID: 9181
		CFB,
		// Token: 0x040023DE RID: 9182
		CTS
	}
}
