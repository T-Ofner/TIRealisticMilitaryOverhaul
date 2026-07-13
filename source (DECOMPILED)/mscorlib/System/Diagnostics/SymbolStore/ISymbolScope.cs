using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x02000A76 RID: 2678
	[ComVisible(true)]
	public interface ISymbolScope
	{
		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x060061EA RID: 25066
		int EndOffset { get; }

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x060061EB RID: 25067
		ISymbolMethod Method { get; }

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x060061EC RID: 25068
		ISymbolScope Parent { get; }

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x060061ED RID: 25069
		int StartOffset { get; }

		// Token: 0x060061EE RID: 25070
		ISymbolScope[] GetChildren();

		// Token: 0x060061EF RID: 25071
		ISymbolVariable[] GetLocals();

		// Token: 0x060061F0 RID: 25072
		ISymbolNamespace[] GetNamespaces();
	}
}
