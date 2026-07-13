using System;

namespace System.Threading
{
	// Token: 0x02000461 RID: 1121
	internal static class PlatformHelper
	{
		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x0600358C RID: 13708 RVA: 0x000C64D0 File Offset: 0x000C46D0
		internal static int ProcessorCount
		{
			get
			{
				int tickCount = Environment.TickCount;
				int num = PlatformHelper.s_processorCount;
				if (num == 0 || tickCount - PlatformHelper.s_lastProcessorCountRefreshTicks >= 30000)
				{
					num = (PlatformHelper.s_processorCount = Environment.ProcessorCount);
					PlatformHelper.s_lastProcessorCountRefreshTicks = tickCount;
				}
				return num;
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x0600358D RID: 13709 RVA: 0x000C6515 File Offset: 0x000C4715
		internal static bool IsSingleProcessor
		{
			get
			{
				return PlatformHelper.ProcessorCount == 1;
			}
		}

		// Token: 0x04001C8D RID: 7309
		private const int PROCESSOR_COUNT_REFRESH_INTERVAL_MS = 30000;

		// Token: 0x04001C8E RID: 7310
		private static volatile int s_processorCount;

		// Token: 0x04001C8F RID: 7311
		private static volatile int s_lastProcessorCountRefreshTicks;
	}
}
