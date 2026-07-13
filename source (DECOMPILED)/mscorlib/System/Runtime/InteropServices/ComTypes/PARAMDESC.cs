using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000991 RID: 2449
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct PARAMDESC
	{
		// Token: 0x04002E98 RID: 11928
		public IntPtr lpVarValue;

		// Token: 0x04002E99 RID: 11929
		public PARAMFLAG wParamFlags;
	}
}
