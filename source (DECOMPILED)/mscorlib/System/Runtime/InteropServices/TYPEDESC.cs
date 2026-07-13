using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008FD RID: 2301
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.TYPEDESC instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct TYPEDESC
	{
		// Token: 0x04002D3B RID: 11579
		public IntPtr lpValue;

		// Token: 0x04002D3C RID: 11580
		public short vt;
	}
}
