using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002AB RID: 683
	internal sealed class BlobHeap : Heap
	{
		// Token: 0x06001179 RID: 4473 RVA: 0x00037813 File Offset: 0x00035A13
		public BlobHeap(byte[] data)
			: base(data)
		{
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x0003781C File Offset: 0x00035A1C
		public byte[] Read(uint index)
		{
			if (index == 0U || (ulong)index > (ulong)((long)(this.data.Length - 1)))
			{
				return Empty<byte>.Array;
			}
			int num = (int)index;
			int num2 = (int)this.data.ReadCompressedUInt32(ref num);
			if (num2 > this.data.Length - num)
			{
				return Empty<byte>.Array;
			}
			byte[] array = new byte[num2];
			Buffer.BlockCopy(this.data, num, array, 0, num2);
			return array;
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x0003787C File Offset: 0x00035A7C
		public void GetView(uint signature, out byte[] buffer, out int index, out int length)
		{
			if (signature == 0U || (ulong)signature > (ulong)((long)(this.data.Length - 1)))
			{
				buffer = null;
				index = (length = 0);
				return;
			}
			buffer = this.data;
			index = (int)signature;
			length = (int)buffer.ReadCompressedUInt32(ref index);
		}
	}
}
