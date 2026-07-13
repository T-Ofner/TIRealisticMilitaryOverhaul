using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008F8 RID: 2296
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.FUNCDESC instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	public struct FUNCDESC
	{
		// Token: 0x04002D1C RID: 11548
		public int memid;

		// Token: 0x04002D1D RID: 11549
		public IntPtr lprgscode;

		// Token: 0x04002D1E RID: 11550
		public IntPtr lprgelemdescParam;

		// Token: 0x04002D1F RID: 11551
		public FUNCKIND funckind;

		// Token: 0x04002D20 RID: 11552
		public INVOKEKIND invkind;

		// Token: 0x04002D21 RID: 11553
		public CALLCONV callconv;

		// Token: 0x04002D22 RID: 11554
		public short cParams;

		// Token: 0x04002D23 RID: 11555
		public short cParamsOpt;

		// Token: 0x04002D24 RID: 11556
		public short oVft;

		// Token: 0x04002D25 RID: 11557
		public short cScodes;

		// Token: 0x04002D26 RID: 11558
		public ELEMDESC elemdescFunc;

		// Token: 0x04002D27 RID: 11559
		public short wFuncFlags;
	}
}
