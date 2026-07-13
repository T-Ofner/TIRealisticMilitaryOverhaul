using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008FC RID: 2300
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.PARAMDESC instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct PARAMDESC
	{
		// Token: 0x04002D39 RID: 11577
		public IntPtr lpVarValue;

		// Token: 0x04002D3A RID: 11578
		public PARAMFLAG wParamFlags;
	}
}
