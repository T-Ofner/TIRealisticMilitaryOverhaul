using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000410 RID: 1040
	internal interface IUsedNamespace
	{
		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06001652 RID: 5714
		IName Alias { get; }

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06001653 RID: 5715
		IName NamespaceName { get; }
	}
}
