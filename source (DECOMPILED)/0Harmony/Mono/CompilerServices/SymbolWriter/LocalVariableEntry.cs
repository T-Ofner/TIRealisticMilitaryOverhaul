using System;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x0200031E RID: 798
	internal struct LocalVariableEntry
	{
		// Token: 0x0600140B RID: 5131 RVA: 0x0003FF27 File Offset: 0x0003E127
		public LocalVariableEntry(int index, string name, int block)
		{
			this.Index = index;
			this.Name = name;
			this.BlockIndex = block;
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x0003FF3E File Offset: 0x0003E13E
		internal LocalVariableEntry(MonoSymbolFile file, MyBinaryReader reader)
		{
			this.Index = reader.ReadLeb128();
			this.Name = reader.ReadString();
			this.BlockIndex = reader.ReadLeb128();
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x0003FF64 File Offset: 0x0003E164
		internal void Write(MonoSymbolFile file, MyBinaryWriter bw)
		{
			bw.WriteLeb128(this.Index);
			bw.Write(this.Name);
			bw.WriteLeb128(this.BlockIndex);
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x0003FF8A File Offset: 0x0003E18A
		public override string ToString()
		{
			return string.Format("[LocalVariable {0}:{1}:{2}]", this.Name, this.Index, this.BlockIndex - 1);
		}

		// Token: 0x04000A23 RID: 2595
		public readonly int Index;

		// Token: 0x04000A24 RID: 2596
		public readonly string Name;

		// Token: 0x04000A25 RID: 2597
		public readonly int BlockIndex;
	}
}
