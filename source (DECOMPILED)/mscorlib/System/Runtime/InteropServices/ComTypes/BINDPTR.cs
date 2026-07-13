using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000987 RID: 2439
	[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
	public struct BINDPTR
	{
		// Token: 0x04002E46 RID: 11846
		[FieldOffset(0)]
		public IntPtr lpfuncdesc;

		// Token: 0x04002E47 RID: 11847
		[FieldOffset(0)]
		public IntPtr lpvardesc;

		// Token: 0x04002E48 RID: 11848
		[FieldOffset(0)]
		public IntPtr lptcomp;
	}
}
