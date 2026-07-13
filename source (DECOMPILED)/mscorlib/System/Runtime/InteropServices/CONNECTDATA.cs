using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008F2 RID: 2290
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.CONNECTDATA instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct CONNECTDATA
	{
		// Token: 0x04002CE8 RID: 11496
		[MarshalAs(UnmanagedType.Interface)]
		public object pUnk;

		// Token: 0x04002CE9 RID: 11497
		public int dwCookie;
	}
}
