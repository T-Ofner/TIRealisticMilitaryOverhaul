using System;
using System.Collections;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x0200032F RID: 815
	internal class NamespaceInfo
	{
		// Token: 0x04000A8B RID: 2699
		public string Name;

		// Token: 0x04000A8C RID: 2700
		public int NamespaceID;

		// Token: 0x04000A8D RID: 2701
		public ArrayList UsingClauses = new ArrayList();
	}
}
