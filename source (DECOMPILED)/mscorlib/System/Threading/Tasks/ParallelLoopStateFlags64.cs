using System;

namespace System.Threading.Tasks
{
	// Token: 0x020004E6 RID: 1254
	internal class ParallelLoopStateFlags64 : ParallelLoopStateFlags
	{
		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x060039E1 RID: 14817 RVA: 0x000D1C83 File Offset: 0x000CFE83
		internal long LowestBreakIteration
		{
			get
			{
				if (IntPtr.Size >= 8)
				{
					return this.m_lowestBreakIteration;
				}
				return Interlocked.Read(ref this.m_lowestBreakIteration);
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x060039E2 RID: 14818 RVA: 0x000D1CA0 File Offset: 0x000CFEA0
		internal long? NullableLowestBreakIteration
		{
			get
			{
				if (this.m_lowestBreakIteration == 9223372036854775807L)
				{
					return null;
				}
				if (IntPtr.Size >= 8)
				{
					return new long?(this.m_lowestBreakIteration);
				}
				return new long?(Interlocked.Read(ref this.m_lowestBreakIteration));
			}
		}

		// Token: 0x060039E3 RID: 14819 RVA: 0x000D1CEC File Offset: 0x000CFEEC
		internal bool ShouldExitLoop(long CallerIteration)
		{
			int loopStateFlags = base.LoopStateFlags;
			return loopStateFlags != ParallelLoopStateFlags.PLS_NONE && ((loopStateFlags & (ParallelLoopStateFlags.PLS_EXCEPTIONAL | ParallelLoopStateFlags.PLS_STOPPED | ParallelLoopStateFlags.PLS_CANCELED)) != 0 || ((loopStateFlags & ParallelLoopStateFlags.PLS_BROKEN) != 0 && CallerIteration > this.LowestBreakIteration));
		}

		// Token: 0x060039E4 RID: 14820 RVA: 0x000D1D38 File Offset: 0x000CFF38
		internal bool ShouldExitLoop()
		{
			int loopStateFlags = base.LoopStateFlags;
			return loopStateFlags != ParallelLoopStateFlags.PLS_NONE && (loopStateFlags & (ParallelLoopStateFlags.PLS_EXCEPTIONAL | ParallelLoopStateFlags.PLS_CANCELED)) != 0;
		}

		// Token: 0x04001E47 RID: 7751
		internal long m_lowestBreakIteration = long.MaxValue;
	}
}
