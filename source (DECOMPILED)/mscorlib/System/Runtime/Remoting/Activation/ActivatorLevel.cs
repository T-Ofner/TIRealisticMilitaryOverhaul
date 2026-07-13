using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Activation
{
	// Token: 0x020007BB RID: 1979
	[ComVisible(true)]
	[Serializable]
	public enum ActivatorLevel
	{
		// Token: 0x04002A6D RID: 10861
		Construction = 4,
		// Token: 0x04002A6E RID: 10862
		Context = 8,
		// Token: 0x04002A6F RID: 10863
		AppDomain = 12,
		// Token: 0x04002A70 RID: 10864
		Process = 16,
		// Token: 0x04002A71 RID: 10865
		Machine = 20
	}
}
