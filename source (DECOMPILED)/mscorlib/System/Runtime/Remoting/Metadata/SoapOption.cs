using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Metadata
{
	// Token: 0x020007CA RID: 1994
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum SoapOption
	{
		// Token: 0x04002A85 RID: 10885
		None = 0,
		// Token: 0x04002A86 RID: 10886
		AlwaysIncludeTypes = 1,
		// Token: 0x04002A87 RID: 10887
		XsdString = 2,
		// Token: 0x04002A88 RID: 10888
		EmbedAll = 4,
		// Token: 0x04002A89 RID: 10889
		Option1 = 8,
		// Token: 0x04002A8A RID: 10890
		Option2 = 16
	}
}
