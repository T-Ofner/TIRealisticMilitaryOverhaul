using System;
using System.Runtime.CompilerServices;

namespace System.Buffers
{
	// Token: 0x02000477 RID: 1143
	internal abstract class MemoryManager<[Nullable(2)] T> : IMemoryOwner<T>, IDisposable, IPinnable
	{
		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x060018FA RID: 6394 RVA: 0x00052140 File Offset: 0x00050340
		[Nullable(new byte[] { 0, 1 })]
		public virtual global::System.Memory<T> Memory
		{
			[return: Nullable(new byte[] { 0, 1 })]
			get
			{
				return new global::System.Memory<T>(this, this.GetSpan().Length);
			}
		}

		// Token: 0x060018FB RID: 6395
		[return: Nullable(new byte[] { 0, 1 })]
		public abstract global::System.Span<T> GetSpan();

		// Token: 0x060018FC RID: 6396
		public abstract MemoryHandle Pin(int elementIndex = 0);

		// Token: 0x060018FD RID: 6397
		public abstract void Unpin();

		// Token: 0x060018FE RID: 6398 RVA: 0x00052161 File Offset: 0x00050361
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: Nullable(new byte[] { 0, 1 })]
		protected global::System.Memory<T> CreateMemory(int length)
		{
			return new global::System.Memory<T>(this, length);
		}

		// Token: 0x060018FF RID: 6399 RVA: 0x0005216A File Offset: 0x0005036A
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[return: Nullable(new byte[] { 0, 1 })]
		protected global::System.Memory<T> CreateMemory(int start, int length)
		{
			return new global::System.Memory<T>(this, start, length);
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x00052174 File Offset: 0x00050374
		protected internal virtual bool TryGetArray([Nullable(new byte[] { 0, 1 })] out ArraySegment<T> segment)
		{
			segment = default(ArraySegment<T>);
			return false;
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x0005217E File Offset: 0x0005037E
		void IDisposable.Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001902 RID: 6402
		protected abstract void Dispose(bool disposing);
	}
}
