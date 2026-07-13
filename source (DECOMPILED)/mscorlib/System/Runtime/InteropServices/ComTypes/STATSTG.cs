using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000984 RID: 2436
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct STATSTG
	{
		// Token: 0x04002E34 RID: 11828
		public string pwcsName;

		// Token: 0x04002E35 RID: 11829
		public int type;

		// Token: 0x04002E36 RID: 11830
		public long cbSize;

		// Token: 0x04002E37 RID: 11831
		public FILETIME mtime;

		// Token: 0x04002E38 RID: 11832
		public FILETIME ctime;

		// Token: 0x04002E39 RID: 11833
		public FILETIME atime;

		// Token: 0x04002E3A RID: 11834
		public int grfMode;

		// Token: 0x04002E3B RID: 11835
		public int grfLocksSupported;

		// Token: 0x04002E3C RID: 11836
		public Guid clsid;

		// Token: 0x04002E3D RID: 11837
		public int grfStateBits;

		// Token: 0x04002E3E RID: 11838
		public int reserved;
	}
}
