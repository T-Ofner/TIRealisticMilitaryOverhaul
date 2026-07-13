using System;
using System.Collections.Generic;
using Mono.Cecil.PE;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002B3 RID: 691
	internal sealed class BlobHeapBuffer : HeapBuffer
	{
		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060011A7 RID: 4519 RVA: 0x00037DF5 File Offset: 0x00035FF5
		public override bool IsEmpty
		{
			get
			{
				return this.length <= 1;
			}
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x00037FFF File Offset: 0x000361FF
		public BlobHeapBuffer()
			: base(1)
		{
			base.WriteByte(0);
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x00038020 File Offset: 0x00036220
		public uint GetBlobIndex(ByteBuffer blob)
		{
			uint position;
			if (this.blobs.TryGetValue(blob, out position))
			{
				return position;
			}
			position = (uint)this.position;
			this.WriteBlob(blob);
			this.blobs.Add(blob, position);
			return position;
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x0003805B File Offset: 0x0003625B
		private void WriteBlob(ByteBuffer blob)
		{
			base.WriteCompressedUInt32((uint)blob.length);
			base.WriteBytes(blob);
		}

		// Token: 0x0400066C RID: 1644
		private readonly Dictionary<ByteBuffer, uint> blobs = new Dictionary<ByteBuffer, uint>(new ByteBufferEqualityComparer());
	}
}
