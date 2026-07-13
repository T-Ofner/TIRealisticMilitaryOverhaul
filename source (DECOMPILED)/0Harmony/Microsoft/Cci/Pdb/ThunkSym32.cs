using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003DB RID: 987
	internal struct ThunkSym32
	{
		// Token: 0x04000E3B RID: 3643
		internal uint parent;

		// Token: 0x04000E3C RID: 3644
		internal uint end;

		// Token: 0x04000E3D RID: 3645
		internal uint next;

		// Token: 0x04000E3E RID: 3646
		internal uint off;

		// Token: 0x04000E3F RID: 3647
		internal ushort seg;

		// Token: 0x04000E40 RID: 3648
		internal ushort len;

		// Token: 0x04000E41 RID: 3649
		internal byte ord;

		// Token: 0x04000E42 RID: 3650
		internal string name;

		// Token: 0x04000E43 RID: 3651
		internal byte[] variant;
	}
}
