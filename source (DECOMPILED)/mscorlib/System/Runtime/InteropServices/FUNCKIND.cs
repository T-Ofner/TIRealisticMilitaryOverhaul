using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000904 RID: 2308
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.FUNCKIND instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[Serializable]
	public enum FUNCKIND
	{
		// Token: 0x04002D55 RID: 11605
		FUNC_VIRTUAL,
		// Token: 0x04002D56 RID: 11606
		FUNC_PUREVIRTUAL,
		// Token: 0x04002D57 RID: 11607
		FUNC_NONVIRTUAL,
		// Token: 0x04002D58 RID: 11608
		FUNC_STATIC,
		// Token: 0x04002D59 RID: 11609
		FUNC_DISPATCH
	}
}
