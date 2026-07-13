using System;
using System.Runtime.InteropServices;

namespace System.Security.Principal
{
	// Token: 0x02000629 RID: 1577
	[ComVisible(true)]
	[Serializable]
	public enum TokenImpersonationLevel
	{
		// Token: 0x04002285 RID: 8837
		Anonymous = 1,
		// Token: 0x04002286 RID: 8838
		Delegation = 4,
		// Token: 0x04002287 RID: 8839
		Identification = 2,
		// Token: 0x04002288 RID: 8840
		Impersonation,
		// Token: 0x04002289 RID: 8841
		None = 0
	}
}
