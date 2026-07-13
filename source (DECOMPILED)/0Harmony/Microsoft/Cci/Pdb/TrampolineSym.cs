using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003DD RID: 989
	internal struct TrampolineSym
	{
		// Token: 0x04000E47 RID: 3655
		internal ushort trampType;

		// Token: 0x04000E48 RID: 3656
		internal ushort cbThunk;

		// Token: 0x04000E49 RID: 3657
		internal uint offThunk;

		// Token: 0x04000E4A RID: 3658
		internal uint offTarget;

		// Token: 0x04000E4B RID: 3659
		internal ushort sectThunk;

		// Token: 0x04000E4C RID: 3660
		internal ushort sectTarget;
	}
}
