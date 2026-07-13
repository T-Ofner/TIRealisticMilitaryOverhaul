using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200098D RID: 2445
	public struct FUNCDESC
	{
		// Token: 0x04002E7B RID: 11899
		public int memid;

		// Token: 0x04002E7C RID: 11900
		public IntPtr lprgscode;

		// Token: 0x04002E7D RID: 11901
		public IntPtr lprgelemdescParam;

		// Token: 0x04002E7E RID: 11902
		public FUNCKIND funckind;

		// Token: 0x04002E7F RID: 11903
		public INVOKEKIND invkind;

		// Token: 0x04002E80 RID: 11904
		public CALLCONV callconv;

		// Token: 0x04002E81 RID: 11905
		public short cParams;

		// Token: 0x04002E82 RID: 11906
		public short cParamsOpt;

		// Token: 0x04002E83 RID: 11907
		public short oVft;

		// Token: 0x04002E84 RID: 11908
		public short cScodes;

		// Token: 0x04002E85 RID: 11909
		public ELEMDESC elemdescFunc;

		// Token: 0x04002E86 RID: 11910
		public short wFuncFlags;
	}
}
