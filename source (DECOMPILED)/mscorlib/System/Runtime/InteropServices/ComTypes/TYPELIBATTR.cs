using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020009A3 RID: 2467
	[Serializable]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct TYPELIBATTR
	{
		// Token: 0x04002EF6 RID: 12022
		public Guid guid;

		// Token: 0x04002EF7 RID: 12023
		public int lcid;

		// Token: 0x04002EF8 RID: 12024
		public SYSKIND syskind;

		// Token: 0x04002EF9 RID: 12025
		public short wMajorVerNum;

		// Token: 0x04002EFA RID: 12026
		public short wMinorVerNum;

		// Token: 0x04002EFB RID: 12027
		public LIBFLAGS wLibFlags;
	}
}
