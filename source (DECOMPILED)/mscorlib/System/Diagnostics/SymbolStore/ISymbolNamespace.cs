using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x02000A74 RID: 2676
	[ComVisible(true)]
	public interface ISymbolNamespace
	{
		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x060061DD RID: 25053
		string Name { get; }

		// Token: 0x060061DE RID: 25054
		ISymbolNamespace[] GetNamespaces();

		// Token: 0x060061DF RID: 25055
		ISymbolVariable[] GetVariables();
	}
}
