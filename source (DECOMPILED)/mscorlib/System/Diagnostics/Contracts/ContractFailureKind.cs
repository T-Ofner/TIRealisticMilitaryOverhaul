using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x02000A8A RID: 2698
	public enum ContractFailureKind
	{
		// Token: 0x040030F7 RID: 12535
		Precondition,
		// Token: 0x040030F8 RID: 12536
		Postcondition,
		// Token: 0x040030F9 RID: 12537
		PostconditionOnException,
		// Token: 0x040030FA RID: 12538
		Invariant,
		// Token: 0x040030FB RID: 12539
		Assert,
		// Token: 0x040030FC RID: 12540
		Assume
	}
}
