using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002B8 RID: 696
	internal sealed class GuidHeap : Heap
	{
		// Token: 0x060011B0 RID: 4528 RVA: 0x00037813 File Offset: 0x00035A13
		public GuidHeap(byte[] data)
			: base(data)
		{
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x00038134 File Offset: 0x00036334
		public Guid Read(uint index)
		{
			if (index == 0U || (ulong)(index - 1U + 16U) > (ulong)((long)this.data.Length))
			{
				return default(Guid);
			}
			byte[] array = new byte[16];
			Buffer.BlockCopy(this.data, (int)((index - 1U) * 16U), array, 0, 16);
			return new Guid(array);
		}
	}
}
