using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003E7 RID: 999
	internal struct ProcSymIa64
	{
		// Token: 0x04000E83 RID: 3715
		internal uint parent;

		// Token: 0x04000E84 RID: 3716
		internal uint end;

		// Token: 0x04000E85 RID: 3717
		internal uint next;

		// Token: 0x04000E86 RID: 3718
		internal uint len;

		// Token: 0x04000E87 RID: 3719
		internal uint dbgStart;

		// Token: 0x04000E88 RID: 3720
		internal uint dbgEnd;

		// Token: 0x04000E89 RID: 3721
		internal uint typind;

		// Token: 0x04000E8A RID: 3722
		internal uint off;

		// Token: 0x04000E8B RID: 3723
		internal ushort seg;

		// Token: 0x04000E8C RID: 3724
		internal ushort retReg;

		// Token: 0x04000E8D RID: 3725
		internal byte flags;

		// Token: 0x04000E8E RID: 3726
		internal string name;
	}
}
