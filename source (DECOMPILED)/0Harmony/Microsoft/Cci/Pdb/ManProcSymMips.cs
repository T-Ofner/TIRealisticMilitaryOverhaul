using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003DA RID: 986
	internal struct ManProcSymMips
	{
		// Token: 0x04000E2B RID: 3627
		internal uint parent;

		// Token: 0x04000E2C RID: 3628
		internal uint end;

		// Token: 0x04000E2D RID: 3629
		internal uint next;

		// Token: 0x04000E2E RID: 3630
		internal uint len;

		// Token: 0x04000E2F RID: 3631
		internal uint dbgStart;

		// Token: 0x04000E30 RID: 3632
		internal uint dbgEnd;

		// Token: 0x04000E31 RID: 3633
		internal uint regSave;

		// Token: 0x04000E32 RID: 3634
		internal uint fpSave;

		// Token: 0x04000E33 RID: 3635
		internal uint intOff;

		// Token: 0x04000E34 RID: 3636
		internal uint fpOff;

		// Token: 0x04000E35 RID: 3637
		internal uint token;

		// Token: 0x04000E36 RID: 3638
		internal uint off;

		// Token: 0x04000E37 RID: 3639
		internal ushort seg;

		// Token: 0x04000E38 RID: 3640
		internal byte retReg;

		// Token: 0x04000E39 RID: 3641
		internal byte frameReg;

		// Token: 0x04000E3A RID: 3642
		internal string name;
	}
}
