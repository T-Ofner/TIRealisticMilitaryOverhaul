using System;
using Mono.Cecil.PE;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002AF RID: 687
	internal abstract class HeapBuffer : ByteBuffer
	{
		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06001197 RID: 4503 RVA: 0x00037D69 File Offset: 0x00035F69
		public bool IsLarge
		{
			get
			{
				return this.length > 65535;
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06001198 RID: 4504
		public abstract bool IsEmpty { get; }

		// Token: 0x06001199 RID: 4505 RVA: 0x00037D78 File Offset: 0x00035F78
		protected HeapBuffer(int length)
			: base(length)
		{
		}
	}
}
