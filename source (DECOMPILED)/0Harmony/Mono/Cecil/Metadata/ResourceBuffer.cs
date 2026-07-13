using System;
using Mono.Cecil.PE;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002AD RID: 685
	internal sealed class ResourceBuffer : ByteBuffer
	{
		// Token: 0x06001191 RID: 4497 RVA: 0x00037CEB File Offset: 0x00035EEB
		public ResourceBuffer()
			: base(0)
		{
		}

		// Token: 0x06001192 RID: 4498 RVA: 0x00037CF4 File Offset: 0x00035EF4
		public uint AddResource(byte[] resource)
		{
			uint position = (uint)this.position;
			base.WriteInt32(resource.Length);
			base.WriteBytes(resource);
			return position;
		}
	}
}
