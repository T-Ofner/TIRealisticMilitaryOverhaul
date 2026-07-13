using System;
using Unity.Collections.LowLevel.Unsafe;

namespace Unity.Collections
{
	// Token: 0x02000083 RID: 131
	[NativeContainer]
	internal struct NativeArrayDispose
	{
		// Token: 0x06000249 RID: 585 RVA: 0x00004A70 File Offset: 0x00002C70
		public void Dispose()
		{
			UnsafeUtility.Free(this.m_Buffer, this.m_AllocatorLabel);
		}

		// Token: 0x040001DB RID: 475
		[NativeDisableUnsafePtrRestriction]
		internal unsafe void* m_Buffer;

		// Token: 0x040001DC RID: 476
		internal Allocator m_AllocatorLabel;
	}
}
