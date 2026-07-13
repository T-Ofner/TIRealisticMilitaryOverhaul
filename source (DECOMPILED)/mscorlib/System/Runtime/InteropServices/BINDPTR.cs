using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200090D RID: 2317
	[Obsolete]
	[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
	public struct BINDPTR
	{
		// Token: 0x04002D88 RID: 11656
		[FieldOffset(0)]
		public IntPtr lpfuncdesc;

		// Token: 0x04002D89 RID: 11657
		[FieldOffset(0)]
		public IntPtr lptcomp;

		// Token: 0x04002D8A RID: 11658
		[FieldOffset(0)]
		public IntPtr lpvardesc;
	}
}
