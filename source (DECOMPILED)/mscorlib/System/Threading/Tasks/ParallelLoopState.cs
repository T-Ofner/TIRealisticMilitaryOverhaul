using System;
using System.Diagnostics;
using System.Security.Permissions;
using Unity;

namespace System.Threading.Tasks
{
	// Token: 0x020004E1 RID: 1249
	[DebuggerDisplay("ShouldExitCurrentIteration = {ShouldExitCurrentIteration}")]
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
	public class ParallelLoopState
	{
		// Token: 0x060039BB RID: 14779 RVA: 0x000D1890 File Offset: 0x000CFA90
		internal ParallelLoopState(ParallelLoopStateFlags fbase)
		{
			this.m_flagsBase = fbase;
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x060039BC RID: 14780 RVA: 0x000D189F File Offset: 0x000CFA9F
		internal virtual bool InternalShouldExitCurrentIteration
		{
			get
			{
				throw new NotSupportedException(Environment.GetResourceString("This method is not supported."));
			}
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x060039BD RID: 14781 RVA: 0x000D18B0 File Offset: 0x000CFAB0
		public bool ShouldExitCurrentIteration
		{
			get
			{
				return this.InternalShouldExitCurrentIteration;
			}
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x060039BE RID: 14782 RVA: 0x000D18B8 File Offset: 0x000CFAB8
		public bool IsStopped
		{
			get
			{
				return (this.m_flagsBase.LoopStateFlags & ParallelLoopStateFlags.PLS_STOPPED) != 0;
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x060039BF RID: 14783 RVA: 0x000D18CE File Offset: 0x000CFACE
		public bool IsExceptional
		{
			get
			{
				return (this.m_flagsBase.LoopStateFlags & ParallelLoopStateFlags.PLS_EXCEPTIONAL) != 0;
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x060039C0 RID: 14784 RVA: 0x000D189F File Offset: 0x000CFA9F
		internal virtual long? InternalLowestBreakIteration
		{
			get
			{
				throw new NotSupportedException(Environment.GetResourceString("This method is not supported."));
			}
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x060039C1 RID: 14785 RVA: 0x000D18E4 File Offset: 0x000CFAE4
		public long? LowestBreakIteration
		{
			get
			{
				return this.InternalLowestBreakIteration;
			}
		}

		// Token: 0x060039C2 RID: 14786 RVA: 0x000D18EC File Offset: 0x000CFAEC
		public void Stop()
		{
			this.m_flagsBase.Stop();
		}

		// Token: 0x060039C3 RID: 14787 RVA: 0x000D189F File Offset: 0x000CFA9F
		internal virtual void InternalBreak()
		{
			throw new NotSupportedException(Environment.GetResourceString("This method is not supported."));
		}

		// Token: 0x060039C4 RID: 14788 RVA: 0x000D18F9 File Offset: 0x000CFAF9
		public void Break()
		{
			this.InternalBreak();
		}

		// Token: 0x060039C5 RID: 14789 RVA: 0x000D1904 File Offset: 0x000CFB04
		internal static void Break(int iteration, ParallelLoopStateFlags32 pflags)
		{
			int pls_NONE = ParallelLoopStateFlags.PLS_NONE;
			if (pflags.AtomicLoopStateUpdate(ParallelLoopStateFlags.PLS_BROKEN, ParallelLoopStateFlags.PLS_STOPPED | ParallelLoopStateFlags.PLS_EXCEPTIONAL | ParallelLoopStateFlags.PLS_CANCELED, ref pls_NONE))
			{
				int num = pflags.m_lowestBreakIteration;
				if (iteration < num)
				{
					SpinWait spinWait = default(SpinWait);
					while (Interlocked.CompareExchange(ref pflags.m_lowestBreakIteration, iteration, num) != num)
					{
						spinWait.SpinOnce();
						num = pflags.m_lowestBreakIteration;
						if (iteration > num)
						{
							break;
						}
					}
				}
				return;
			}
			if ((pls_NONE & ParallelLoopStateFlags.PLS_STOPPED) != 0)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Break was called after Stop was called."));
			}
		}

		// Token: 0x060039C6 RID: 14790 RVA: 0x000D198C File Offset: 0x000CFB8C
		internal static void Break(long iteration, ParallelLoopStateFlags64 pflags)
		{
			int pls_NONE = ParallelLoopStateFlags.PLS_NONE;
			if (pflags.AtomicLoopStateUpdate(ParallelLoopStateFlags.PLS_BROKEN, ParallelLoopStateFlags.PLS_STOPPED | ParallelLoopStateFlags.PLS_EXCEPTIONAL | ParallelLoopStateFlags.PLS_CANCELED, ref pls_NONE))
			{
				long num = pflags.LowestBreakIteration;
				if (iteration < num)
				{
					SpinWait spinWait = default(SpinWait);
					while (Interlocked.CompareExchange(ref pflags.m_lowestBreakIteration, iteration, num) != num)
					{
						spinWait.SpinOnce();
						num = pflags.LowestBreakIteration;
						if (iteration > num)
						{
							break;
						}
					}
				}
				return;
			}
			if ((pls_NONE & ParallelLoopStateFlags.PLS_STOPPED) != 0)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Break was called after Stop was called."));
			}
		}

		// Token: 0x060039C7 RID: 14791 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal ParallelLoopState()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001E3B RID: 7739
		private ParallelLoopStateFlags m_flagsBase;
	}
}
