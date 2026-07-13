using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006E2 RID: 1762
	public static class Metrics
	{
		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x060028FE RID: 10494 RVA: 0x000DAC72 File Offset: 0x000D8E72
		public static float lastFrametime
		{
			get
			{
				return TIFrameTiming.lastFrametime;
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x060028FF RID: 10495 RVA: 0x000DAC79 File Offset: 0x000D8E79
		public static float lastFramerate
		{
			get
			{
				return 1f / TIFrameTiming.lastFrametime;
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06002900 RID: 10496 RVA: 0x000DAC86 File Offset: 0x000D8E86
		public static double secondsSinceStartOfUpdate
		{
			get
			{
				return TIFrameTiming.secondsSinceStartOfUpdate;
			}
		}

		// Token: 0x06002901 RID: 10497 RVA: 0x000DAC8D File Offset: 0x000D8E8D
		public static float GetAverageFrametime(int frameCount)
		{
			return TIFrameTiming.GetAverageFrametime(frameCount);
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x000DAC95 File Offset: 0x000D8E95
		public static float GetAverageFramerate(int frameCount)
		{
			return 1f / TIFrameTiming.GetAverageFrametime(frameCount);
		}
	}
}
