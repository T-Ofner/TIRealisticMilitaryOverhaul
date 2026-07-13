using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003D8 RID: 984
	internal struct ProcSym32
	{
		// Token: 0x04000E14 RID: 3604
		internal uint parent;

		// Token: 0x04000E15 RID: 3605
		internal uint end;

		// Token: 0x04000E16 RID: 3606
		internal uint next;

		// Token: 0x04000E17 RID: 3607
		internal uint len;

		// Token: 0x04000E18 RID: 3608
		internal uint dbgStart;

		// Token: 0x04000E19 RID: 3609
		internal uint dbgEnd;

		// Token: 0x04000E1A RID: 3610
		internal uint typind;

		// Token: 0x04000E1B RID: 3611
		internal uint off;

		// Token: 0x04000E1C RID: 3612
		internal ushort seg;

		// Token: 0x04000E1D RID: 3613
		internal byte flags;

		// Token: 0x04000E1E RID: 3614
		internal string name;
	}
}
