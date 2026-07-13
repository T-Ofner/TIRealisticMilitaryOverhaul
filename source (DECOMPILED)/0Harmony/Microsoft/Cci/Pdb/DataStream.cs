using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000409 RID: 1033
	internal class DataStream
	{
		// Token: 0x06001646 RID: 5702 RVA: 0x00002B15 File Offset: 0x00000D15
		internal DataStream()
		{
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x000450B1 File Offset: 0x000432B1
		internal DataStream(int contentSize, BitAccess bits, int count)
		{
			this.contentSize = contentSize;
			if (count > 0)
			{
				this.pages = new int[count];
				bits.ReadInt32(this.pages);
			}
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x000450DC File Offset: 0x000432DC
		internal void Read(PdbReader reader, BitAccess bits)
		{
			bits.MinCapacity(this.contentSize);
			this.Read(reader, 0, bits.Buffer, 0, this.contentSize);
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x00045100 File Offset: 0x00043300
		internal void Read(PdbReader reader, int position, byte[] bytes, int offset, int data)
		{
			if (position + data > this.contentSize)
			{
				throw new PdbException("DataStream can't read off end of stream. (pos={0},siz={1})", new object[] { position, data });
			}
			if (position == this.contentSize)
			{
				return;
			}
			int i = data;
			int num = position / reader.pageSize;
			int num2 = position % reader.pageSize;
			if (num2 != 0)
			{
				int num3 = reader.pageSize - num2;
				if (num3 > i)
				{
					num3 = i;
				}
				reader.Seek(this.pages[num], num2);
				reader.Read(bytes, offset, num3);
				offset += num3;
				i -= num3;
				num++;
			}
			while (i > 0)
			{
				int num4 = reader.pageSize;
				if (num4 > i)
				{
					num4 = i;
				}
				reader.Seek(this.pages[num], 0);
				reader.Read(bytes, offset, num4);
				offset += num4;
				i -= num4;
				num++;
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x0600164A RID: 5706 RVA: 0x000451D5 File Offset: 0x000433D5
		internal int Length
		{
			get
			{
				return this.contentSize;
			}
		}

		// Token: 0x04000F27 RID: 3879
		internal int contentSize;

		// Token: 0x04000F28 RID: 3880
		internal int[] pages;
	}
}
