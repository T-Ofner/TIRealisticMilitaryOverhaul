using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Buffers
{
	// Token: 0x02000476 RID: 1142
	internal struct MemoryHandle : IDisposable
	{
		// Token: 0x060018F7 RID: 6391 RVA: 0x000520E4 File Offset: 0x000502E4
		[CLSCompliant(false)]
		public unsafe MemoryHandle(void* pointer, GCHandle handle = default(GCHandle), [Nullable(2)] IPinnable pinnable = null)
		{
			this._pointer = pointer;
			this._handle = handle;
			this._pinnable = pinnable;
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x000520FB File Offset: 0x000502FB
		[CLSCompliant(false)]
		public unsafe void* Pointer
		{
			get
			{
				return this._pointer;
			}
		}

		// Token: 0x060018F9 RID: 6393 RVA: 0x00052103 File Offset: 0x00050303
		public void Dispose()
		{
			if (this._handle.IsAllocated)
			{
				this._handle.Free();
			}
			if (this._pinnable != null)
			{
				this._pinnable.Unpin();
				this._pinnable = null;
			}
			this._pointer = null;
		}

		// Token: 0x04001044 RID: 4164
		private unsafe void* _pointer;

		// Token: 0x04001045 RID: 4165
		private GCHandle _handle;

		// Token: 0x04001046 RID: 4166
		[Nullable(2)]
		private IPinnable _pinnable;
	}
}
