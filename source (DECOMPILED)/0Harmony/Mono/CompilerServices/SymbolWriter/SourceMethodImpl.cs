using System;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x0200032E RID: 814
	internal class SourceMethodImpl : IMethodDef
	{
		// Token: 0x0600149E RID: 5278 RVA: 0x000423F2 File Offset: 0x000405F2
		public SourceMethodImpl(string name, int token, int namespaceID)
		{
			this.name = name;
			this.token = token;
			this.namespaceID = namespaceID;
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x0600149F RID: 5279 RVA: 0x0004240F File Offset: 0x0004060F
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x060014A0 RID: 5280 RVA: 0x00042417 File Offset: 0x00040617
		public int NamespaceID
		{
			get
			{
				return this.namespaceID;
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x060014A1 RID: 5281 RVA: 0x0004241F File Offset: 0x0004061F
		public int Token
		{
			get
			{
				return this.token;
			}
		}

		// Token: 0x04000A88 RID: 2696
		private string name;

		// Token: 0x04000A89 RID: 2697
		private int token;

		// Token: 0x04000A8A RID: 2698
		private int namespaceID;
	}
}
