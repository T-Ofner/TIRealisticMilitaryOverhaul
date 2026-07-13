using System;

namespace System.Threading.Tasks
{
	// Token: 0x020004E4 RID: 1252
	internal class ParallelLoopStateFlags
	{
		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x060039D4 RID: 14804 RVA: 0x000D1AB8 File Offset: 0x000CFCB8
		internal int LoopStateFlags
		{
			get
			{
				return this.m_LoopStateFlags;
			}
		}

		// Token: 0x060039D5 RID: 14805 RVA: 0x000D1AC4 File Offset: 0x000CFCC4
		internal bool AtomicLoopStateUpdate(int newState, int illegalStates)
		{
			int num = 0;
			return this.AtomicLoopStateUpdate(newState, illegalStates, ref num);
		}

		// Token: 0x060039D6 RID: 14806 RVA: 0x000D1AE0 File Offset: 0x000CFCE0
		internal bool AtomicLoopStateUpdate(int newState, int illegalStates, ref int oldState)
		{
			SpinWait spinWait = default(SpinWait);
			for (;;)
			{
				oldState = this.m_LoopStateFlags;
				if ((oldState & illegalStates) != 0)
				{
					break;
				}
				if (Interlocked.CompareExchange(ref this.m_LoopStateFlags, oldState | newState, oldState) == oldState)
				{
					return true;
				}
				spinWait.SpinOnce();
			}
			return false;
		}

		// Token: 0x060039D7 RID: 14807 RVA: 0x000D1B26 File Offset: 0x000CFD26
		internal void SetExceptional()
		{
			this.AtomicLoopStateUpdate(ParallelLoopStateFlags.PLS_EXCEPTIONAL, ParallelLoopStateFlags.PLS_NONE);
		}

		// Token: 0x060039D8 RID: 14808 RVA: 0x000D1B39 File Offset: 0x000CFD39
		internal void Stop()
		{
			if (!this.AtomicLoopStateUpdate(ParallelLoopStateFlags.PLS_STOPPED, ParallelLoopStateFlags.PLS_BROKEN))
			{
				throw new InvalidOperationException(Environment.GetResourceString("Stop was called after Break was called."));
			}
		}

		// Token: 0x060039D9 RID: 14809 RVA: 0x000D1B5D File Offset: 0x000CFD5D
		internal bool Cancel()
		{
			return this.AtomicLoopStateUpdate(ParallelLoopStateFlags.PLS_CANCELED, ParallelLoopStateFlags.PLS_NONE);
		}

		// Token: 0x04001E40 RID: 7744
		internal static int PLS_NONE;

		// Token: 0x04001E41 RID: 7745
		internal static int PLS_EXCEPTIONAL = 1;

		// Token: 0x04001E42 RID: 7746
		internal static int PLS_BROKEN = 2;

		// Token: 0x04001E43 RID: 7747
		internal static int PLS_STOPPED = 4;

		// Token: 0x04001E44 RID: 7748
		internal static int PLS_CANCELED = 8;

		// Token: 0x04001E45 RID: 7749
		private volatile int m_LoopStateFlags = ParallelLoopStateFlags.PLS_NONE;
	}
}
