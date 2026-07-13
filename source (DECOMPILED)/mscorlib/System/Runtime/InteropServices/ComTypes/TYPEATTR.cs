using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200098C RID: 2444
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct TYPEATTR
	{
		// Token: 0x04002E68 RID: 11880
		public const int MEMBER_ID_NIL = -1;

		// Token: 0x04002E69 RID: 11881
		public Guid guid;

		// Token: 0x04002E6A RID: 11882
		public int lcid;

		// Token: 0x04002E6B RID: 11883
		public int dwReserved;

		// Token: 0x04002E6C RID: 11884
		public int memidConstructor;

		// Token: 0x04002E6D RID: 11885
		public int memidDestructor;

		// Token: 0x04002E6E RID: 11886
		public IntPtr lpstrSchema;

		// Token: 0x04002E6F RID: 11887
		public int cbSizeInstance;

		// Token: 0x04002E70 RID: 11888
		public TYPEKIND typekind;

		// Token: 0x04002E71 RID: 11889
		public short cFuncs;

		// Token: 0x04002E72 RID: 11890
		public short cVars;

		// Token: 0x04002E73 RID: 11891
		public short cImplTypes;

		// Token: 0x04002E74 RID: 11892
		public short cbSizeVft;

		// Token: 0x04002E75 RID: 11893
		public short cbAlignment;

		// Token: 0x04002E76 RID: 11894
		public TYPEFLAGS wTypeFlags;

		// Token: 0x04002E77 RID: 11895
		public short wMajorVerNum;

		// Token: 0x04002E78 RID: 11896
		public short wMinorVerNum;

		// Token: 0x04002E79 RID: 11897
		public TYPEDESC tdescAlias;

		// Token: 0x04002E7A RID: 11898
		public IDLDESC idldescType;
	}
}
