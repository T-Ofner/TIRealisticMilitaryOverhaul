using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008FA RID: 2298
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.IDLDESC instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct IDLDESC
	{
		// Token: 0x04002D2E RID: 11566
		public int dwReserved;

		// Token: 0x04002D2F RID: 11567
		public IDLFLAG wIDLFlags;
	}
}
