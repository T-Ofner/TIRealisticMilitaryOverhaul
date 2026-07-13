using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000927 RID: 2343
	[Obsolete]
	[Serializable]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct TYPELIBATTR
	{
		// Token: 0x04002DEA RID: 11754
		public Guid guid;

		// Token: 0x04002DEB RID: 11755
		public int lcid;

		// Token: 0x04002DEC RID: 11756
		public SYSKIND syskind;

		// Token: 0x04002DED RID: 11757
		public short wMajorVerNum;

		// Token: 0x04002DEE RID: 11758
		public short wMinorVerNum;

		// Token: 0x04002DEF RID: 11759
		public LIBFLAGS wLibFlags;
	}
}
