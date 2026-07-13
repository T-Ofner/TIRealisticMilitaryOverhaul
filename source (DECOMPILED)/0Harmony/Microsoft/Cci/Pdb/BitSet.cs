using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x0200034E RID: 846
	internal struct BitSet
	{
		// Token: 0x06001642 RID: 5698 RVA: 0x0004503F File Offset: 0x0004323F
		internal BitSet(BitAccess bits)
		{
			bits.ReadInt32(out this.size);
			this.words = new uint[this.size];
			bits.ReadUInt32(this.words);
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x0004506C File Offset: 0x0004326C
		internal bool IsSet(int index)
		{
			int num = index / 32;
			return num < this.size && (this.words[num] & BitSet.GetBit(index)) > 0U;
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x0004509B File Offset: 0x0004329B
		private static uint GetBit(int index)
		{
			return 1U << index % 32;
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06001645 RID: 5701 RVA: 0x000450A6 File Offset: 0x000432A6
		internal bool IsEmpty
		{
			get
			{
				return this.size == 0;
			}
		}

		// Token: 0x04000AC7 RID: 2759
		private int size;

		// Token: 0x04000AC8 RID: 2760
		private uint[] words;
	}
}
