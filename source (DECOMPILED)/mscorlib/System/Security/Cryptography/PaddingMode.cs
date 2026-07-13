using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x0200064C RID: 1612
	[ComVisible(true)]
	[Serializable]
	public enum PaddingMode
	{
		// Token: 0x040023E0 RID: 9184
		None = 1,
		// Token: 0x040023E1 RID: 9185
		PKCS7,
		// Token: 0x040023E2 RID: 9186
		Zeros,
		// Token: 0x040023E3 RID: 9187
		ANSIX923,
		// Token: 0x040023E4 RID: 9188
		ISO10126
	}
}
