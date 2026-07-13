using System;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x0200031C RID: 796
	internal class CodeBlockEntry
	{
		// Token: 0x06001406 RID: 5126 RVA: 0x0003FDF1 File Offset: 0x0003DFF1
		public CodeBlockEntry(int index, int parent, CodeBlockEntry.Type type, int start_offset)
		{
			this.Index = index;
			this.Parent = parent;
			this.BlockType = type;
			this.StartOffset = start_offset;
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x0003FE18 File Offset: 0x0003E018
		internal CodeBlockEntry(int index, MyBinaryReader reader)
		{
			this.Index = index;
			int num = reader.ReadLeb128();
			this.BlockType = (CodeBlockEntry.Type)(num & 63);
			this.Parent = reader.ReadLeb128();
			this.StartOffset = reader.ReadLeb128();
			this.EndOffset = reader.ReadLeb128();
			if ((num & 64) != 0)
			{
				int num2 = (int)reader.ReadInt16();
				reader.BaseStream.Position += (long)num2;
			}
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x0003FE88 File Offset: 0x0003E088
		public void Close(int end_offset)
		{
			this.EndOffset = end_offset;
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x0003FE91 File Offset: 0x0003E091
		internal void Write(MyBinaryWriter bw)
		{
			bw.WriteLeb128((int)this.BlockType);
			bw.WriteLeb128(this.Parent);
			bw.WriteLeb128(this.StartOffset);
			bw.WriteLeb128(this.EndOffset);
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x0003FEC4 File Offset: 0x0003E0C4
		public override string ToString()
		{
			return string.Format("[CodeBlock {0}:{1}:{2}:{3}:{4}]", new object[] { this.Index, this.Parent, this.BlockType, this.StartOffset, this.EndOffset });
		}

		// Token: 0x04000A19 RID: 2585
		public int Index;

		// Token: 0x04000A1A RID: 2586
		public int Parent;

		// Token: 0x04000A1B RID: 2587
		public CodeBlockEntry.Type BlockType;

		// Token: 0x04000A1C RID: 2588
		public int StartOffset;

		// Token: 0x04000A1D RID: 2589
		public int EndOffset;

		// Token: 0x0200031D RID: 797
		public enum Type
		{
			// Token: 0x04000A1F RID: 2591
			Lexical = 1,
			// Token: 0x04000A20 RID: 2592
			CompilerGenerated,
			// Token: 0x04000A21 RID: 2593
			IteratorBody,
			// Token: 0x04000A22 RID: 2594
			IteratorDispatcher
		}
	}
}
