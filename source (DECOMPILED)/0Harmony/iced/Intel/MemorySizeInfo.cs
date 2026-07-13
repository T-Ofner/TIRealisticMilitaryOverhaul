using System;

namespace Iced.Intel
{
	// Token: 0x0200062A RID: 1578
	internal readonly struct MemorySizeInfo
	{
		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x060021FA RID: 8698 RVA: 0x0006E4B7 File Offset: 0x0006C6B7
		public MemorySize MemorySize
		{
			get
			{
				return (MemorySize)this.memorySize;
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x060021FB RID: 8699 RVA: 0x0006E4BF File Offset: 0x0006C6BF
		public int Size
		{
			get
			{
				return (int)this.size;
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x060021FC RID: 8700 RVA: 0x0006E4C7 File Offset: 0x0006C6C7
		public int ElementSize
		{
			get
			{
				return (int)this.elementSize;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x060021FD RID: 8701 RVA: 0x0006E4CF File Offset: 0x0006C6CF
		public MemorySize ElementType
		{
			get
			{
				return (MemorySize)this.elementType;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x060021FE RID: 8702 RVA: 0x0006E4D7 File Offset: 0x0006C6D7
		public bool IsSigned
		{
			get
			{
				return this.isSigned;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x060021FF RID: 8703 RVA: 0x0006E4DF File Offset: 0x0006C6DF
		public bool IsBroadcast
		{
			get
			{
				return this.isBroadcast;
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06002200 RID: 8704 RVA: 0x0006E4E7 File Offset: 0x0006C6E7
		public bool IsPacked
		{
			get
			{
				return this.elementSize < this.size;
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06002201 RID: 8705 RVA: 0x0006E4F7 File Offset: 0x0006C6F7
		public int ElementCount
		{
			get
			{
				if (this.elementSize != this.size)
				{
					return (int)(this.size / this.elementSize);
				}
				return 1;
			}
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x0006E518 File Offset: 0x0006C718
		public MemorySizeInfo(MemorySize memorySize, int size, int elementSize, MemorySize elementType, bool isSigned, bool isBroadcast)
		{
			if (size < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_size();
			}
			if (elementSize < 0)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_elementSize();
			}
			if (elementSize > size)
			{
				ThrowHelper.ThrowArgumentOutOfRangeException_elementSize();
			}
			this.memorySize = (byte)memorySize;
			this.size = (ushort)size;
			this.elementSize = (ushort)elementSize;
			this.elementType = (byte)elementType;
			this.isSigned = isSigned;
			this.isBroadcast = isBroadcast;
		}

		// Token: 0x04002AD2 RID: 10962
		private readonly ushort size;

		// Token: 0x04002AD3 RID: 10963
		private readonly ushort elementSize;

		// Token: 0x04002AD4 RID: 10964
		private readonly byte memorySize;

		// Token: 0x04002AD5 RID: 10965
		private readonly byte elementType;

		// Token: 0x04002AD6 RID: 10966
		private readonly bool isSigned;

		// Token: 0x04002AD7 RID: 10967
		private readonly bool isBroadcast;
	}
}
