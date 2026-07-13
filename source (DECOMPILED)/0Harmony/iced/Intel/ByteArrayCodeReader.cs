using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel
{
	// Token: 0x020005FE RID: 1534
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class ByteArrayCodeReader : CodeReader
	{
		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06001F89 RID: 8073 RVA: 0x000645A9 File Offset: 0x000627A9
		// (set) Token: 0x06001F8A RID: 8074 RVA: 0x000645B8 File Offset: 0x000627B8
		public int Position
		{
			get
			{
				return this.currentPosition - this.startPosition;
			}
			set
			{
				if (value > this.Count)
				{
					ThrowHelper.ThrowArgumentOutOfRangeException_value();
				}
				this.currentPosition = this.startPosition + value;
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06001F8B RID: 8075 RVA: 0x000645D6 File Offset: 0x000627D6
		public int Count
		{
			get
			{
				return this.endPosition - this.startPosition;
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06001F8C RID: 8076 RVA: 0x000645E5 File Offset: 0x000627E5
		public bool CanReadByte
		{
			get
			{
				return this.currentPosition < this.endPosition;
			}
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x000645F5 File Offset: 0x000627F5
		public ByteArrayCodeReader(string hexData)
			: this(HexUtils.ToByteArray(hexData))
		{
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x00064603 File Offset: 0x00062803
		public ByteArrayCodeReader(byte[] data)
		{
			if (data == null)
			{
				ThrowHelper.ThrowArgumentNullException_data();
			}
			this.data = data;
			this.currentPosition = 0;
			this.startPosition = 0;
			this.endPosition = data.Length;
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x00064634 File Offset: 0x00062834
		public ByteArrayCodeReader(byte[] data, int index, int count)
		{
			if (data == null)
			{
				ThrowHelper.ThrowArgumentNullException_data();
			}
			this.data = data;
			if (index < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_index();
			}
			if (count < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_count();
			}
			if (index + count > data.Length)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_count();
			}
			this.currentPosition = index;
			this.startPosition = index;
			this.endPosition = index + count;
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x0006468C File Offset: 0x0006288C
		[NullableContext(0)]
		public ByteArrayCodeReader(ArraySegment<byte> data)
		{
			if (data.Array == null)
			{
				ThrowHelper.ThrowArgumentException();
			}
			this.data = data.Array;
			int offset = data.Offset;
			this.currentPosition = offset;
			this.startPosition = offset;
			this.endPosition = offset + data.Count;
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x000646E0 File Offset: 0x000628E0
		public override int ReadByte()
		{
			if (this.currentPosition >= this.endPosition)
			{
				return -1;
			}
			byte[] array = this.data;
			int num = this.currentPosition;
			this.currentPosition = num + 1;
			return array[num];
		}

		// Token: 0x040015C2 RID: 5570
		private readonly byte[] data;

		// Token: 0x040015C3 RID: 5571
		private int currentPosition;

		// Token: 0x040015C4 RID: 5572
		private readonly int startPosition;

		// Token: 0x040015C5 RID: 5573
		private readonly int endPosition;
	}
}
