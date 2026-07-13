using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000375 RID: 885
	internal struct LeafMFunc
	{
		// Token: 0x04000C79 RID: 3193
		internal uint rvtype;

		// Token: 0x04000C7A RID: 3194
		internal uint classtype;

		// Token: 0x04000C7B RID: 3195
		internal uint thistype;

		// Token: 0x04000C7C RID: 3196
		internal byte calltype;

		// Token: 0x04000C7D RID: 3197
		internal byte reserved;

		// Token: 0x04000C7E RID: 3198
		internal ushort parmcount;

		// Token: 0x04000C7F RID: 3199
		internal uint arglist;

		// Token: 0x04000C80 RID: 3200
		internal int thisadjust;
	}
}
