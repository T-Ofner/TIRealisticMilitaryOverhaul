using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000992 RID: 2450
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct TYPEDESC
	{
		// Token: 0x04002E9A RID: 11930
		public IntPtr lpValue;

		// Token: 0x04002E9B RID: 11931
		public short vt;
	}
}
