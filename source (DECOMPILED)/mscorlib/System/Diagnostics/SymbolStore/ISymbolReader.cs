using System;
using System.Runtime.InteropServices;

namespace System.Diagnostics.SymbolStore
{
	// Token: 0x02000A75 RID: 2677
	[ComVisible(true)]
	public interface ISymbolReader
	{
		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x060061E0 RID: 25056
		SymbolToken UserEntryPoint { get; }

		// Token: 0x060061E1 RID: 25057
		ISymbolDocument GetDocument(string url, Guid language, Guid languageVendor, Guid documentType);

		// Token: 0x060061E2 RID: 25058
		ISymbolDocument[] GetDocuments();

		// Token: 0x060061E3 RID: 25059
		ISymbolVariable[] GetGlobalVariables();

		// Token: 0x060061E4 RID: 25060
		ISymbolMethod GetMethod(SymbolToken method);

		// Token: 0x060061E5 RID: 25061
		ISymbolMethod GetMethod(SymbolToken method, int version);

		// Token: 0x060061E6 RID: 25062
		ISymbolMethod GetMethodFromDocumentPosition(ISymbolDocument document, int line, int column);

		// Token: 0x060061E7 RID: 25063
		ISymbolNamespace[] GetNamespaces();

		// Token: 0x060061E8 RID: 25064
		byte[] GetSymAttribute(SymbolToken parent, string name);

		// Token: 0x060061E9 RID: 25065
		ISymbolVariable[] GetVariables(SymbolToken parent);
	}
}
