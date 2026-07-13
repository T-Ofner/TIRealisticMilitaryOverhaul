using System;

namespace System.Threading
{
	// Token: 0x020004B4 RID: 1204
	public sealed class PreAllocatedOverlapped : IDisposable
	{
		// Token: 0x0600386D RID: 14445 RVA: 0x000CC896 File Offset: 0x000CAA96
		[CLSCompliant(false)]
		public PreAllocatedOverlapped(IOCompletionCallback callback, object state, object pinData)
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x0600386E RID: 14446 RVA: 0x00002194 File Offset: 0x00000394
		public void Dispose()
		{
		}
	}
}
