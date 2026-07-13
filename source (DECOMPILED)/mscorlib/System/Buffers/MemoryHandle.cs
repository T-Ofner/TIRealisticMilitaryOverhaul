using System;
using System.Runtime.InteropServices;

namespace System.Buffers
{
	// Token: 0x020009A7 RID: 2471
	public struct MemoryHandle : IDisposable
	{
		// Token: 0x06005A5A RID: 23130 RVA: 0x0012C3DB File Offset: 0x0012A5DB
		public unsafe MemoryHandle(IRetainable retainable, void* pinnedPointer = null, GCHandle handle = default(GCHandle))
		{
			this._retainable = retainable;
			this._pointer = pinnedPointer;
			this._handle = handle;
		}

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x06005A5B RID: 23131 RVA: 0x0012C3F2 File Offset: 0x0012A5F2
		public unsafe void* PinnedPointer
		{
			get
			{
				return this._pointer;
			}
		}

		// Token: 0x06005A5C RID: 23132 RVA: 0x0012C3FA File Offset: 0x0012A5FA
		internal unsafe void AddOffset(int offset)
		{
			if (this._pointer == null)
			{
				ThrowHelper.ThrowArgumentNullException(ExceptionArgument.pointer);
				return;
			}
			this._pointer = (void*)((byte*)this._pointer + offset);
		}

		// Token: 0x06005A5D RID: 23133 RVA: 0x0012C41C File Offset: 0x0012A61C
		public void Dispose()
		{
			if (this._handle.IsAllocated)
			{
				this._handle.Free();
			}
			if (this._retainable != null)
			{
				this._retainable.Release();
				this._retainable = null;
			}
			this._pointer = null;
		}

		// Token: 0x04002EFC RID: 12028
		private IRetainable _retainable;

		// Token: 0x04002EFD RID: 12029
		private unsafe void* _pointer;

		// Token: 0x04002EFE RID: 12030
		private GCHandle _handle;
	}
}
