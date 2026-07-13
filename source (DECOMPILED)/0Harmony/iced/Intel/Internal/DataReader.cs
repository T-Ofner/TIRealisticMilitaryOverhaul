using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.Internal
{
	// Token: 0x02000639 RID: 1593
	internal ref struct DataReader
	{
		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06002238 RID: 8760 RVA: 0x0006E899 File Offset: 0x0006CA99
		// (set) Token: 0x06002239 RID: 8761 RVA: 0x0006E8A1 File Offset: 0x0006CAA1
		public int Index
		{
			readonly get
			{
				return this.index;
			}
			set
			{
				this.index = value;
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x0600223A RID: 8762 RVA: 0x0006E8AA File Offset: 0x0006CAAA
		public readonly bool CanRead
		{
			get
			{
				return this.index < this.data.Length;
			}
		}

		// Token: 0x0600223B RID: 8763 RVA: 0x0006E8BF File Offset: 0x0006CABF
		public DataReader(global::System.ReadOnlySpan<byte> data)
		{
			this = new DataReader(data, 0);
		}

		// Token: 0x0600223C RID: 8764 RVA: 0x0006E8C9 File Offset: 0x0006CAC9
		public DataReader(global::System.ReadOnlySpan<byte> data, int maxStringLength)
		{
			this.data = data;
			this.stringData = ((maxStringLength == 0) ? Array2.Empty<char>() : new char[maxStringLength]);
			this.index = 0;
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x0006E8F0 File Offset: 0x0006CAF0
		public unsafe byte ReadByte()
		{
			int num = this.index;
			this.index = num + 1;
			return *this.data[num];
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x0006E91C File Offset: 0x0006CB1C
		public uint ReadCompressedUInt32()
		{
			uint num = 0U;
			for (int i = 0; i < 32; i += 7)
			{
				uint num2 = (uint)this.ReadByte();
				if ((num2 & 128U) == 0U)
				{
					return num | (num2 << i);
				}
				num |= (num2 & 127U) << i;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x0006E964 File Offset: 0x0006CB64
		[NullableContext(1)]
		public string ReadAsciiString()
		{
			int num = (int)this.ReadByte();
			char[] array = this.stringData;
			for (int i = 0; i < num; i++)
			{
				array[i] = (char)this.ReadByte();
			}
			return new string(array, 0, num);
		}

		// Token: 0x0400337C RID: 13180
		private readonly global::System.ReadOnlySpan<byte> data;

		// Token: 0x0400337D RID: 13181
		private readonly char[] stringData;

		// Token: 0x0400337E RID: 13182
		private int index;
	}
}
