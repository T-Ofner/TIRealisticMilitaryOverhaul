using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008F7 RID: 2295
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.TYPEATTR instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct TYPEATTR
	{
		// Token: 0x04002D09 RID: 11529
		public const int MEMBER_ID_NIL = -1;

		// Token: 0x04002D0A RID: 11530
		public Guid guid;

		// Token: 0x04002D0B RID: 11531
		public int lcid;

		// Token: 0x04002D0C RID: 11532
		public int dwReserved;

		// Token: 0x04002D0D RID: 11533
		public int memidConstructor;

		// Token: 0x04002D0E RID: 11534
		public int memidDestructor;

		// Token: 0x04002D0F RID: 11535
		public IntPtr lpstrSchema;

		// Token: 0x04002D10 RID: 11536
		public int cbSizeInstance;

		// Token: 0x04002D11 RID: 11537
		public TYPEKIND typekind;

		// Token: 0x04002D12 RID: 11538
		public short cFuncs;

		// Token: 0x04002D13 RID: 11539
		public short cVars;

		// Token: 0x04002D14 RID: 11540
		public short cImplTypes;

		// Token: 0x04002D15 RID: 11541
		public short cbSizeVft;

		// Token: 0x04002D16 RID: 11542
		public short cbAlignment;

		// Token: 0x04002D17 RID: 11543
		public TYPEFLAGS wTypeFlags;

		// Token: 0x04002D18 RID: 11544
		public short wMajorVerNum;

		// Token: 0x04002D19 RID: 11545
		public short wMinorVerNum;

		// Token: 0x04002D1A RID: 11546
		public TYPEDESC tdescAlias;

		// Token: 0x04002D1B RID: 11547
		public IDLDESC idldescType;
	}
}
