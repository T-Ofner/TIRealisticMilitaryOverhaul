using System;
using System.Runtime.InteropServices;

namespace System.Threading
{
	// Token: 0x0200049C RID: 1180
	[ComVisible(true)]
	public static class Timeout
	{
		// Token: 0x04001D2C RID: 7468
		[ComVisible(false)]
		public static readonly TimeSpan InfiniteTimeSpan = new TimeSpan(0, 0, 0, 0, -1);

		// Token: 0x04001D2D RID: 7469
		public const int Infinite = -1;

		// Token: 0x04001D2E RID: 7470
		internal const uint UnsignedInfinite = 4294967295U;
	}
}
