using System;
using System.Collections.Generic;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x0200040F RID: 1039
	internal interface INamespaceScope
	{
		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06001651 RID: 5713
		IEnumerable<IUsedNamespace> UsedNamespaces { get; }
	}
}
