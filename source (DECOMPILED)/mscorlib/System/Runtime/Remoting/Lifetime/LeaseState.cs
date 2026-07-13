using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Lifetime
{
	// Token: 0x02000778 RID: 1912
	[ComVisible(true)]
	[Serializable]
	public enum LeaseState
	{
		// Token: 0x04002A0E RID: 10766
		Null,
		// Token: 0x04002A0F RID: 10767
		Initial,
		// Token: 0x04002A10 RID: 10768
		Active,
		// Token: 0x04002A11 RID: 10769
		Renewing,
		// Token: 0x04002A12 RID: 10770
		Expired
	}
}
