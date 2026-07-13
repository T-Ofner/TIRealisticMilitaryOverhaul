using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000999 RID: 2457
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct EXCEPINFO
	{
		// Token: 0x04002EB1 RID: 11953
		public short wCode;

		// Token: 0x04002EB2 RID: 11954
		public short wReserved;

		// Token: 0x04002EB3 RID: 11955
		[MarshalAs(UnmanagedType.BStr)]
		public string bstrSource;

		// Token: 0x04002EB4 RID: 11956
		[MarshalAs(UnmanagedType.BStr)]
		public string bstrDescription;

		// Token: 0x04002EB5 RID: 11957
		[MarshalAs(UnmanagedType.BStr)]
		public string bstrHelpFile;

		// Token: 0x04002EB6 RID: 11958
		public int dwHelpContext;

		// Token: 0x04002EB7 RID: 11959
		public IntPtr pvReserved;

		// Token: 0x04002EB8 RID: 11960
		public IntPtr pfnDeferredFillIn;

		// Token: 0x04002EB9 RID: 11961
		public int scode;
	}
}
