using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x02000A73 RID: 2675
	[ComVisible(true)]
	public interface ISymbolMethod
	{
		// Token: 0x17001186 RID: 4486
		// (get) Token: 0x060061D3 RID: 25043
		ISymbolScope RootScope { get; }

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x060061D4 RID: 25044
		int SequencePointCount { get; }

		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x060061D5 RID: 25045
		SymbolToken Token { get; }

		// Token: 0x060061D6 RID: 25046
		ISymbolNamespace GetNamespace();

		// Token: 0x060061D7 RID: 25047
		int GetOffset(ISymbolDocument document, int line, int column);

		// Token: 0x060061D8 RID: 25048
		ISymbolVariable[] GetParameters();

		// Token: 0x060061D9 RID: 25049
		int[] GetRanges(ISymbolDocument document, int line, int column);

		// Token: 0x060061DA RID: 25050
		ISymbolScope GetScope(int offset);

		// Token: 0x060061DB RID: 25051
		void GetSequencePoints(int[] offsets, ISymbolDocument[] documents, int[] lines, int[] columns, int[] endLines, int[] endColumns);

		// Token: 0x060061DC RID: 25052
		bool GetSourceStartEnd(ISymbolDocument[] docs, int[] lines, int[] columns);
	}
}
