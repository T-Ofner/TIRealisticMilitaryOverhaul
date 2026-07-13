using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003CB RID: 971
	internal struct CompileSym
	{
		// Token: 0x04000DE1 RID: 3553
		internal uint flags;

		// Token: 0x04000DE2 RID: 3554
		internal ushort machine;

		// Token: 0x04000DE3 RID: 3555
		internal ushort verFEMajor;

		// Token: 0x04000DE4 RID: 3556
		internal ushort verFEMinor;

		// Token: 0x04000DE5 RID: 3557
		internal ushort verFEBuild;

		// Token: 0x04000DE6 RID: 3558
		internal ushort verMajor;

		// Token: 0x04000DE7 RID: 3559
		internal ushort verMinor;

		// Token: 0x04000DE8 RID: 3560
		internal ushort verBuild;

		// Token: 0x04000DE9 RID: 3561
		internal string verSt;

		// Token: 0x04000DEA RID: 3562
		internal string[] verArgs;
	}
}
