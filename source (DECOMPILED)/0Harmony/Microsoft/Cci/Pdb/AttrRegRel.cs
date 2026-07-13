using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003E3 RID: 995
	internal struct AttrRegRel
	{
		// Token: 0x04000E65 RID: 3685
		internal uint off;

		// Token: 0x04000E66 RID: 3686
		internal uint typind;

		// Token: 0x04000E67 RID: 3687
		internal ushort reg;

		// Token: 0x04000E68 RID: 3688
		internal uint offCod;

		// Token: 0x04000E69 RID: 3689
		internal ushort segCod;

		// Token: 0x04000E6A RID: 3690
		internal ushort flags;

		// Token: 0x04000E6B RID: 3691
		internal string name;
	}
}
