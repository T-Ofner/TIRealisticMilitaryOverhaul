using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003F0 RID: 1008
	internal struct LocalSym
	{
		// Token: 0x04000EB7 RID: 3767
		internal uint id;

		// Token: 0x04000EB8 RID: 3768
		internal uint typind;

		// Token: 0x04000EB9 RID: 3769
		internal ushort flags;

		// Token: 0x04000EBA RID: 3770
		internal uint idParent;

		// Token: 0x04000EBB RID: 3771
		internal uint offParent;

		// Token: 0x04000EBC RID: 3772
		internal uint expr;

		// Token: 0x04000EBD RID: 3773
		internal uint pad0;

		// Token: 0x04000EBE RID: 3774
		internal uint pad1;

		// Token: 0x04000EBF RID: 3775
		internal string name;
	}
}
