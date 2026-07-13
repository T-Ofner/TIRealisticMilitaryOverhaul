using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000977 RID: 2423
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct CONNECTDATA
	{
		// Token: 0x04002E30 RID: 11824
		[MarshalAs(UnmanagedType.Interface)]
		public object pUnk;

		// Token: 0x04002E31 RID: 11825
		public int dwCookie;
	}
}
