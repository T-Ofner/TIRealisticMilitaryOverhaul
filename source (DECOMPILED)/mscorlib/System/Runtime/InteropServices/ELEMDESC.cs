using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008FE RID: 2302
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.ELEMDESC instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct ELEMDESC
	{
		// Token: 0x04002D3D RID: 11581
		public TYPEDESC tdesc;

		// Token: 0x04002D3E RID: 11582
		public ELEMDESC.DESCUNION desc;

		// Token: 0x020008FF RID: 2303
		[ComVisible(false)]
		[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
		public struct DESCUNION
		{
			// Token: 0x04002D3F RID: 11583
			[FieldOffset(0)]
			public IDLDESC idldesc;

			// Token: 0x04002D40 RID: 11584
			[FieldOffset(0)]
			public PARAMDESC paramdesc;
		}
	}
}
