using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000902 RID: 2306
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.DISPPARAMS instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct DISPPARAMS
	{
		// Token: 0x04002D48 RID: 11592
		public IntPtr rgvarg;

		// Token: 0x04002D49 RID: 11593
		public IntPtr rgdispidNamedArgs;

		// Token: 0x04002D4A RID: 11594
		public int cArgs;

		// Token: 0x04002D4B RID: 11595
		public int cNamedArgs;
	}
}
