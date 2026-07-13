using System;
using System.Runtime.CompilerServices;

namespace System.Buffers
{
	// Token: 0x02000474 RID: 1140
	internal interface IMemoryOwner<[Nullable(2)] T> : IDisposable
	{
		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x060018F4 RID: 6388
		[Nullable(new byte[] { 0, 1 })]
		global::System.Memory<T> Memory
		{
			[return: Nullable(new byte[] { 0, 1 })]
			get;
		}
	}
}
