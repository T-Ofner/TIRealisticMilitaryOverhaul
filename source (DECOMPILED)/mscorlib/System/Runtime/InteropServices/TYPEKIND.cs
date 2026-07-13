using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008F4 RID: 2292
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.TYPEKIND instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Serializable]
	public enum TYPEKIND
	{
		// Token: 0x04002CEB RID: 11499
		TKIND_ENUM,
		// Token: 0x04002CEC RID: 11500
		TKIND_RECORD,
		// Token: 0x04002CED RID: 11501
		TKIND_MODULE,
		// Token: 0x04002CEE RID: 11502
		TKIND_INTERFACE,
		// Token: 0x04002CEF RID: 11503
		TKIND_DISPATCH,
		// Token: 0x04002CF0 RID: 11504
		TKIND_COCLASS,
		// Token: 0x04002CF1 RID: 11505
		TKIND_ALIAS,
		// Token: 0x04002CF2 RID: 11506
		TKIND_UNION,
		// Token: 0x04002CF3 RID: 11507
		TKIND_MAX
	}
}
