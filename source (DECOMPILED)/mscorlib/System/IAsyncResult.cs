using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace System
{
	// Token: 0x02000182 RID: 386
	[ComVisible(true)]
	public interface IAsyncResult
	{
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x0600108B RID: 4235
		bool IsCompleted { get; }

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600108C RID: 4236
		WaitHandle AsyncWaitHandle { get; }

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600108D RID: 4237
		object AsyncState { get; }

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600108E RID: 4238
		bool CompletedSynchronously { get; }
	}
}
