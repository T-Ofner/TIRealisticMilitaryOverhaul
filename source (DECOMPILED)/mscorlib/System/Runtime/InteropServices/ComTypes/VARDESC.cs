using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000996 RID: 2454
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct VARDESC
	{
		// Token: 0x04002EA5 RID: 11941
		public int memid;

		// Token: 0x04002EA6 RID: 11942
		public string lpstrSchema;

		// Token: 0x04002EA7 RID: 11943
		public VARDESC.DESCUNION desc;

		// Token: 0x04002EA8 RID: 11944
		public ELEMDESC elemdescVar;

		// Token: 0x04002EA9 RID: 11945
		public short wVarFlags;

		// Token: 0x04002EAA RID: 11946
		public VARKIND varkind;

		// Token: 0x02000997 RID: 2455
		[StructLayout(LayoutKind.Explicit, CharSet = CharSet.Unicode)]
		public struct DESCUNION
		{
			// Token: 0x04002EAB RID: 11947
			[FieldOffset(0)]
			public int oInst;

			// Token: 0x04002EAC RID: 11948
			[FieldOffset(0)]
			public IntPtr lpvarValue;
		}
	}
}
