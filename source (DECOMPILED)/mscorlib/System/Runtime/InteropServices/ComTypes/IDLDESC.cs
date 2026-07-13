using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200098F RID: 2447
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct IDLDESC
	{
		// Token: 0x04002E8D RID: 11917
		public IntPtr dwReserved;

		// Token: 0x04002E8E RID: 11918
		public IDLFLAG wIDLFlags;
	}
}
