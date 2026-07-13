using System;
using System.Runtime.InteropServices;

namespace System.Threading
{
	// Token: 0x020004B3 RID: 1203
	public sealed class ThreadPoolBoundHandle : IDisposable
	{
		// Token: 0x06003865 RID: 14437 RVA: 0x00002111 File Offset: 0x00000311
		internal ThreadPoolBoundHandle()
		{
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06003866 RID: 14438 RVA: 0x000C9071 File Offset: 0x000C7271
		public SafeHandle Handle
		{
			get
			{
				throw new PlatformNotSupportedException();
			}
		}

		// Token: 0x06003867 RID: 14439 RVA: 0x000C9071 File Offset: 0x000C7271
		[CLSCompliant(false)]
		public unsafe NativeOverlapped* AllocateNativeOverlapped(IOCompletionCallback callback, object state, object pinData)
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x06003868 RID: 14440 RVA: 0x000C9071 File Offset: 0x000C7271
		[CLSCompliant(false)]
		public unsafe NativeOverlapped* AllocateNativeOverlapped(PreAllocatedOverlapped preAllocated)
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x06003869 RID: 14441 RVA: 0x000C9071 File Offset: 0x000C7271
		public static ThreadPoolBoundHandle BindHandle(SafeHandle handle)
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x0600386A RID: 14442 RVA: 0x00002194 File Offset: 0x00000394
		public void Dispose()
		{
		}

		// Token: 0x0600386B RID: 14443 RVA: 0x000C9071 File Offset: 0x000C7271
		[CLSCompliant(false)]
		public unsafe void FreeNativeOverlapped(NativeOverlapped* overlapped)
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x0600386C RID: 14444 RVA: 0x000C9071 File Offset: 0x000C7271
		[CLSCompliant(false)]
		public unsafe static object GetNativeOverlappedState(NativeOverlapped* overlapped)
		{
			throw new PlatformNotSupportedException();
		}
	}
}
