using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000993 RID: 2451
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct ELEMDESC
	{
		// Token: 0x04002E9C RID: 11932
		public TYPEDESC tdesc;

		// Token: 0x04002E9D RID: 11933
		public ELEMDESC.DESCUNION desc;

		// Token: 0x02000994 RID: 2452
		[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
		public struct DESCUNION
		{
			// Token: 0x04002E9E RID: 11934
			[FieldOffset(0)]
			public IDLDESC idldesc;

			// Token: 0x04002E9F RID: 11935
			[FieldOffset(0)]
			public PARAMDESC paramdesc;
		}
	}
}
