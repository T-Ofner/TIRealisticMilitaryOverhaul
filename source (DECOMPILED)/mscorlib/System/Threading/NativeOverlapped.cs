using System;
using System.Runtime.InteropServices;

namespace System.Threading
{
	// Token: 0x020004A9 RID: 1193
	[ComVisible(true)]
	public struct NativeOverlapped
	{
		// Token: 0x04001D46 RID: 7494
		public IntPtr InternalLow;

		// Token: 0x04001D47 RID: 7495
		public IntPtr InternalHigh;

		// Token: 0x04001D48 RID: 7496
		public int OffsetLow;

		// Token: 0x04001D49 RID: 7497
		public int OffsetHigh;

		// Token: 0x04001D4A RID: 7498
		public IntPtr EventHandle;
	}
}
