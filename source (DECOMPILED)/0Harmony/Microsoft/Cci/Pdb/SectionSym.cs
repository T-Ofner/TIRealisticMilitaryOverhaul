using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003F3 RID: 1011
	internal struct SectionSym
	{
		// Token: 0x04000EC7 RID: 3783
		internal ushort isec;

		// Token: 0x04000EC8 RID: 3784
		internal byte align;

		// Token: 0x04000EC9 RID: 3785
		internal byte bReserved;

		// Token: 0x04000ECA RID: 3786
		internal uint rva;

		// Token: 0x04000ECB RID: 3787
		internal uint cb;

		// Token: 0x04000ECC RID: 3788
		internal uint characteristics;

		// Token: 0x04000ECD RID: 3789
		internal string name;
	}
}
