using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000998 RID: 2456
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct DISPPARAMS
	{
		// Token: 0x04002EAD RID: 11949
		public IntPtr rgvarg;

		// Token: 0x04002EAE RID: 11950
		public IntPtr rgdispidNamedArgs;

		// Token: 0x04002EAF RID: 11951
		public int cArgs;

		// Token: 0x04002EB0 RID: 11952
		public int cNamedArgs;
	}
}
