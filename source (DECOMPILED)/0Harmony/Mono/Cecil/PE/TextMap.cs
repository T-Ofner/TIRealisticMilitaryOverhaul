using System;

namespace Mono.Cecil.PE
{
	// Token: 0x020002AA RID: 682
	internal sealed class TextMap
	{
		// Token: 0x0600116C RID: 4460 RVA: 0x00037639 File Offset: 0x00035839
		public void AddMap(TextSegment segment, int length)
		{
			this.map[(int)segment] = new Range(this.GetStart(segment), (uint)length);
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x00037654 File Offset: 0x00035854
		private uint AlignUp(uint value, uint align)
		{
			align -= 1U;
			return (value + align) & ~align;
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x00037664 File Offset: 0x00035864
		public void AddMap(TextSegment segment, int length, int align)
		{
			uint num2;
			if (segment != TextSegment.ImportAddressTable)
			{
				int num = segment - TextSegment.CLIHeader;
				Range range = this.map[num];
				num2 = this.AlignUp(range.Start + range.Length, (uint)align);
				this.map[num].Length = num2 - range.Start;
			}
			else
			{
				num2 = 8192U;
			}
			this.map[(int)segment] = new Range(num2, (uint)length);
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x000376D0 File Offset: 0x000358D0
		public void AddMap(TextSegment segment, Range range)
		{
			this.map[(int)segment] = range;
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x000376DF File Offset: 0x000358DF
		public Range GetRange(TextSegment segment)
		{
			return this.map[(int)segment];
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x000376F0 File Offset: 0x000358F0
		public DataDirectory GetDataDirectory(TextSegment segment)
		{
			Range range = this.map[(int)segment];
			return new DataDirectory((range.Length == 0U) ? 0U : range.Start, range.Length);
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x00037726 File Offset: 0x00035926
		public uint GetRVA(TextSegment segment)
		{
			return this.map[(int)segment].Start;
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x0003773C File Offset: 0x0003593C
		public uint GetNextRVA(TextSegment segment)
		{
			return this.map[(int)segment].Start + this.map[(int)segment].Length;
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x0003776E File Offset: 0x0003596E
		public int GetLength(TextSegment segment)
		{
			return (int)this.map[(int)segment].Length;
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x00037784 File Offset: 0x00035984
		private uint GetStart(TextSegment segment)
		{
			if (segment != TextSegment.ImportAddressTable)
			{
				return this.ComputeStart((int)segment);
			}
			return 8192U;
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x000377A3 File Offset: 0x000359A3
		private uint ComputeStart(int index)
		{
			index--;
			return this.map[index].Start + this.map[index].Length;
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x000377D0 File Offset: 0x000359D0
		public uint GetLength()
		{
			Range range = this.map[16];
			return range.Start - 8192U + range.Length;
		}

		// Token: 0x0400065E RID: 1630
		private readonly Range[] map = new Range[17];
	}
}
