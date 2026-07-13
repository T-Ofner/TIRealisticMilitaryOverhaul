using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003E6 RID: 998
	internal struct ProcSymMips
	{
		// Token: 0x04000E73 RID: 3699
		internal uint parent;

		// Token: 0x04000E74 RID: 3700
		internal uint end;

		// Token: 0x04000E75 RID: 3701
		internal uint next;

		// Token: 0x04000E76 RID: 3702
		internal uint len;

		// Token: 0x04000E77 RID: 3703
		internal uint dbgStart;

		// Token: 0x04000E78 RID: 3704
		internal uint dbgEnd;

		// Token: 0x04000E79 RID: 3705
		internal uint regSave;

		// Token: 0x04000E7A RID: 3706
		internal uint fpSave;

		// Token: 0x04000E7B RID: 3707
		internal uint intOff;

		// Token: 0x04000E7C RID: 3708
		internal uint fpOff;

		// Token: 0x04000E7D RID: 3709
		internal uint typind;

		// Token: 0x04000E7E RID: 3710
		internal uint off;

		// Token: 0x04000E7F RID: 3711
		internal ushort seg;

		// Token: 0x04000E80 RID: 3712
		internal byte retReg;

		// Token: 0x04000E81 RID: 3713
		internal byte frameReg;

		// Token: 0x04000E82 RID: 3714
		internal string name;
	}
}
