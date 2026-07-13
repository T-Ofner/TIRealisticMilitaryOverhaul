using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000924 RID: 2340
	[Obsolete]
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct STATSTG
	{
		// Token: 0x04002DD8 RID: 11736
		public string pwcsName;

		// Token: 0x04002DD9 RID: 11737
		public int type;

		// Token: 0x04002DDA RID: 11738
		public long cbSize;

		// Token: 0x04002DDB RID: 11739
		public FILETIME mtime;

		// Token: 0x04002DDC RID: 11740
		public FILETIME ctime;

		// Token: 0x04002DDD RID: 11741
		public FILETIME atime;

		// Token: 0x04002DDE RID: 11742
		public int grfMode;

		// Token: 0x04002DDF RID: 11743
		public int grfLocksSupported;

		// Token: 0x04002DE0 RID: 11744
		public Guid clsid;

		// Token: 0x04002DE1 RID: 11745
		public int grfStateBits;

		// Token: 0x04002DE2 RID: 11746
		public int reserved;
	}
}
