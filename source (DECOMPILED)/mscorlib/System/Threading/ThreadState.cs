using System;
using System.Runtime.InteropServices;

namespace System.Threading
{
	// Token: 0x0200049A RID: 1178
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum ThreadState
	{
		// Token: 0x04001D22 RID: 7458
		Running = 0,
		// Token: 0x04001D23 RID: 7459
		StopRequested = 1,
		// Token: 0x04001D24 RID: 7460
		SuspendRequested = 2,
		// Token: 0x04001D25 RID: 7461
		Background = 4,
		// Token: 0x04001D26 RID: 7462
		Unstarted = 8,
		// Token: 0x04001D27 RID: 7463
		Stopped = 16,
		// Token: 0x04001D28 RID: 7464
		WaitSleepJoin = 32,
		// Token: 0x04001D29 RID: 7465
		Suspended = 64,
		// Token: 0x04001D2A RID: 7466
		AbortRequested = 128,
		// Token: 0x04001D2B RID: 7467
		Aborted = 256
	}
}
