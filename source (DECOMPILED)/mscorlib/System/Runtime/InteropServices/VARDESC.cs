using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000900 RID: 2304
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.VARDESC instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct VARDESC
	{
		// Token: 0x04002D41 RID: 11585
		public int memid;

		// Token: 0x04002D42 RID: 11586
		public string lpstrSchema;

		// Token: 0x04002D43 RID: 11587
		public ELEMDESC elemdescVar;

		// Token: 0x04002D44 RID: 11588
		public short wVarFlags;

		// Token: 0x04002D45 RID: 11589
		public VarEnum varkind;

		// Token: 0x02000901 RID: 2305
		[ComVisible(false)]
		[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
		public struct DESCUNION
		{
			// Token: 0x04002D46 RID: 11590
			[FieldOffset(0)]
			public int oInst;

			// Token: 0x04002D47 RID: 11591
			[FieldOffset(0)]
			public IntPtr lpvarValue;
		}
	}
}
