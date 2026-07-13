using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007B7 RID: 1975
	[ComVisible(true)]
	[Serializable]
	public enum ServerProcessing
	{
		// Token: 0x04002A64 RID: 10852
		Complete,
		// Token: 0x04002A65 RID: 10853
		OneWay,
		// Token: 0x04002A66 RID: 10854
		Async
	}
}
