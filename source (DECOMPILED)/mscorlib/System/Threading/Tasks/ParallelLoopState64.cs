using System;

namespace System.Threading.Tasks
{
	// Token: 0x020004E3 RID: 1251
	internal class ParallelLoopState64 : ParallelLoopState
	{
		// Token: 0x060039CE RID: 14798 RVA: 0x000D1A64 File Offset: 0x000CFC64
		internal ParallelLoopState64(ParallelLoopStateFlags64 sharedParallelStateFlags)
			: base(sharedParallelStateFlags)
		{
			this.m_sharedParallelStateFlags = sharedParallelStateFlags;
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x060039CF RID: 14799 RVA: 0x000D1A74 File Offset: 0x000CFC74
		// (set) Token: 0x060039D0 RID: 14800 RVA: 0x000D1A7C File Offset: 0x000CFC7C
		internal long CurrentIteration
		{
			get
			{
				return this.m_currentIteration;
			}
			set
			{
				this.m_currentIteration = value;
			}
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x060039D1 RID: 14801 RVA: 0x000D1A85 File Offset: 0x000CFC85
		internal override bool InternalShouldExitCurrentIteration
		{
			get
			{
				return this.m_sharedParallelStateFlags.ShouldExitLoop(this.CurrentIteration);
			}
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x060039D2 RID: 14802 RVA: 0x000D1A98 File Offset: 0x000CFC98
		internal override long? InternalLowestBreakIteration
		{
			get
			{
				return this.m_sharedParallelStateFlags.NullableLowestBreakIteration;
			}
		}

		// Token: 0x060039D3 RID: 14803 RVA: 0x000D1AA5 File Offset: 0x000CFCA5
		internal override void InternalBreak()
		{
			ParallelLoopState.Break(this.CurrentIteration, this.m_sharedParallelStateFlags);
		}

		// Token: 0x04001E3E RID: 7742
		private ParallelLoopStateFlags64 m_sharedParallelStateFlags;

		// Token: 0x04001E3F RID: 7743
		private long m_currentIteration;
	}
}
