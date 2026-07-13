using System;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x02000329 RID: 809
	internal struct NamespaceEntry
	{
		// Token: 0x06001455 RID: 5205 RVA: 0x0004189C File Offset: 0x0003FA9C
		public NamespaceEntry(string name, int index, string[] using_clauses, int parent)
		{
			this.Name = name;
			this.Index = index;
			this.Parent = parent;
			this.UsingClauses = ((using_clauses != null) ? using_clauses : new string[0]);
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x000418C8 File Offset: 0x0003FAC8
		internal NamespaceEntry(MonoSymbolFile file, MyBinaryReader reader)
		{
			this.Name = reader.ReadString();
			this.Index = reader.ReadLeb128();
			this.Parent = reader.ReadLeb128();
			int num = reader.ReadLeb128();
			this.UsingClauses = new string[num];
			for (int i = 0; i < num; i++)
			{
				this.UsingClauses[i] = reader.ReadString();
			}
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x00041928 File Offset: 0x0003FB28
		internal void Write(MonoSymbolFile file, MyBinaryWriter bw)
		{
			bw.Write(this.Name);
			bw.WriteLeb128(this.Index);
			bw.WriteLeb128(this.Parent);
			bw.WriteLeb128(this.UsingClauses.Length);
			foreach (string text in this.UsingClauses)
			{
				bw.Write(text);
			}
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x00041987 File Offset: 0x0003FB87
		public override string ToString()
		{
			return string.Format("[Namespace {0}:{1}:{2}]", this.Name, this.Index, this.Parent);
		}

		// Token: 0x04000A6C RID: 2668
		public readonly string Name;

		// Token: 0x04000A6D RID: 2669
		public readonly int Index;

		// Token: 0x04000A6E RID: 2670
		public readonly int Parent;

		// Token: 0x04000A6F RID: 2671
		public readonly string[] UsingClauses;
	}
}
