using System;

namespace System.Threading.Tasks
{
	// Token: 0x020004E7 RID: 1255
	public struct ParallelLoopResult
	{
		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x060039E6 RID: 14822 RVA: 0x000D1D7D File Offset: 0x000CFF7D
		public bool IsCompleted
		{
			get
			{
				return this.m_completed;
			}
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x060039E7 RID: 14823 RVA: 0x000D1D85 File Offset: 0x000CFF85
		public long? LowestBreakIteration
		{
			get
			{
				return this.m_lowestBreakIteration;
			}
		}

		// Token: 0x04001E48 RID: 7752
		internal bool m_completed;

		// Token: 0x04001E49 RID: 7753
		internal long? m_lowestBreakIteration;
	}
}
