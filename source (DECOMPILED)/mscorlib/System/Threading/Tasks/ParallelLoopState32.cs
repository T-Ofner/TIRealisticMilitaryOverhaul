using System;

namespace System.Threading.Tasks
{
	// Token: 0x020004E2 RID: 1250
	internal class ParallelLoopState32 : ParallelLoopState
	{
		// Token: 0x060039C8 RID: 14792 RVA: 0x000D1A10 File Offset: 0x000CFC10
		internal ParallelLoopState32(ParallelLoopStateFlags32 sharedParallelStateFlags)
			: base(sharedParallelStateFlags)
		{
			this.m_sharedParallelStateFlags = sharedParallelStateFlags;
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x060039C9 RID: 14793 RVA: 0x000D1A20 File Offset: 0x000CFC20
		// (set) Token: 0x060039CA RID: 14794 RVA: 0x000D1A28 File Offset: 0x000CFC28
		internal int CurrentIteration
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

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x060039CB RID: 14795 RVA: 0x000D1A31 File Offset: 0x000CFC31
		internal override bool InternalShouldExitCurrentIteration
		{
			get
			{
				return this.m_sharedParallelStateFlags.ShouldExitLoop(this.CurrentIteration);
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x060039CC RID: 14796 RVA: 0x000D1A44 File Offset: 0x000CFC44
		internal override long? InternalLowestBreakIteration
		{
			get
			{
				return this.m_sharedParallelStateFlags.NullableLowestBreakIteration;
			}
		}

		// Token: 0x060039CD RID: 14797 RVA: 0x000D1A51 File Offset: 0x000CFC51
		internal override void InternalBreak()
		{
			ParallelLoopState.Break(this.CurrentIteration, this.m_sharedParallelStateFlags);
		}

		// Token: 0x04001E3C RID: 7740
		private ParallelLoopStateFlags32 m_sharedParallelStateFlags;

		// Token: 0x04001E3D RID: 7741
		private int m_currentIteration;
	}
}
