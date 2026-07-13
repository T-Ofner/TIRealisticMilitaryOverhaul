using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003D1 RID: 977
	internal struct FrameRelSym
	{
		// Token: 0x04000DF3 RID: 3571
		internal int off;

		// Token: 0x04000DF4 RID: 3572
		internal uint typind;

		// Token: 0x04000DF5 RID: 3573
		internal uint offCod;

		// Token: 0x04000DF6 RID: 3574
		internal ushort segCod;

		// Token: 0x04000DF7 RID: 3575
		internal ushort flags;

		// Token: 0x04000DF8 RID: 3576
		internal string name;
	}
}
