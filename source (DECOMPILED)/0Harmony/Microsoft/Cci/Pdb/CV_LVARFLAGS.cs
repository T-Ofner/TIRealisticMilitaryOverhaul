using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x020003B8 RID: 952
	[Flags]
	internal enum CV_LVARFLAGS : ushort
	{
		// Token: 0x04000D8A RID: 3466
		fIsParam = 1,
		// Token: 0x04000D8B RID: 3467
		fAddrTaken = 2,
		// Token: 0x04000D8C RID: 3468
		fCompGenx = 4,
		// Token: 0x04000D8D RID: 3469
		fIsAggregate = 8,
		// Token: 0x04000D8E RID: 3470
		fIsAggregated = 16,
		// Token: 0x04000D8F RID: 3471
		fIsAliased = 32,
		// Token: 0x04000D90 RID: 3472
		fIsAlias = 64
	}
}
