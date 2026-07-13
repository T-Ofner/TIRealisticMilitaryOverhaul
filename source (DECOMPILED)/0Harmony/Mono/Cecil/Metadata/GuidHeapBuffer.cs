using System;
using System.Collections.Generic;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002B0 RID: 688
	internal sealed class GuidHeapBuffer : HeapBuffer
	{
		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x0600119A RID: 4506 RVA: 0x00037D81 File Offset: 0x00035F81
		public override bool IsEmpty
		{
			get
			{
				return this.length == 0;
			}
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x00037D8C File Offset: 0x00035F8C
		public GuidHeapBuffer()
			: base(16)
		{
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x00037DA4 File Offset: 0x00035FA4
		public uint GetGuidIndex(Guid guid)
		{
			uint num;
			if (this.guids.TryGetValue(guid, out num))
			{
				return num;
			}
			num = (uint)(this.guids.Count + 1);
			this.WriteGuid(guid);
			this.guids.Add(guid, num);
			return num;
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x00037DE6 File Offset: 0x00035FE6
		private void WriteGuid(Guid guid)
		{
			base.WriteBytes(guid.ToByteArray());
		}

		// Token: 0x0400066A RID: 1642
		private readonly Dictionary<Guid, uint> guids = new Dictionary<Guid, uint>();
	}
}
