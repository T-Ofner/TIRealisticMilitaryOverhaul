using System;
using Mono.Cecil.PE;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002AE RID: 686
	internal sealed class DataBuffer : ByteBuffer
	{
		// Token: 0x06001193 RID: 4499 RVA: 0x00037D0C File Offset: 0x00035F0C
		public DataBuffer()
			: base(0)
		{
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x00037D1C File Offset: 0x00035F1C
		private void Align(int align)
		{
			align--;
			base.WriteBytes(((this.position + align) & ~align) - this.position);
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x00037D3B File Offset: 0x00035F3B
		public uint AddData(byte[] data, int align)
		{
			if (this.buffer_align < align)
			{
				this.buffer_align = align;
			}
			this.Align(align);
			uint position = (uint)this.position;
			base.WriteBytes(data);
			return position;
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06001196 RID: 4502 RVA: 0x00037D61 File Offset: 0x00035F61
		public int BufferAlign
		{
			get
			{
				return this.buffer_align;
			}
		}

		// Token: 0x04000669 RID: 1641
		private int buffer_align = 4;
	}
}
