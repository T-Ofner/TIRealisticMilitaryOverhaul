using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000903 RID: 2307
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.EXCEPINFO instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct EXCEPINFO
	{
		// Token: 0x04002D4C RID: 11596
		public short wCode;

		// Token: 0x04002D4D RID: 11597
		public short wReserved;

		// Token: 0x04002D4E RID: 11598
		[MarshalAs(UnmanagedType.BStr)]
		public string bstrSource;

		// Token: 0x04002D4F RID: 11599
		[MarshalAs(UnmanagedType.BStr)]
		public string bstrDescription;

		// Token: 0x04002D50 RID: 11600
		[MarshalAs(UnmanagedType.BStr)]
		public string bstrHelpFile;

		// Token: 0x04002D51 RID: 11601
		public int dwHelpContext;

		// Token: 0x04002D52 RID: 11602
		public IntPtr pvReserved;

		// Token: 0x04002D53 RID: 11603
		public IntPtr pfnDeferredFillIn;
	}
}
