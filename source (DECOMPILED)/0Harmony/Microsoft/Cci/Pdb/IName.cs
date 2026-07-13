using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000411 RID: 1041
	internal interface IName
	{
		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06001654 RID: 5716
		int UniqueKey { get; }

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06001655 RID: 5717
		int UniqueKeyIgnoringCase { get; }

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06001656 RID: 5718
		string Value { get; }
	}
}
