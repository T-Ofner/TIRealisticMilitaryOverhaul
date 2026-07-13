using System;
using System.Runtime.CompilerServices;

namespace System.Buffers
{
	// Token: 0x02000473 RID: 1139
	[NullableContext(2)]
	internal interface IBufferWriter<T>
	{
		// Token: 0x060018F1 RID: 6385
		void Advance(int count);

		// Token: 0x060018F2 RID: 6386
		[return: Nullable(new byte[] { 0, 1 })]
		global::System.Memory<T> GetMemory(int sizeHint = 0);

		// Token: 0x060018F3 RID: 6387
		[return: Nullable(new byte[] { 0, 1 })]
		global::System.Span<T> GetSpan(int sizeHint = 0);
	}
}
