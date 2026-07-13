using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Threading
{
	// Token: 0x02000456 RID: 1110
	[DebuggerDisplay("Initial Count={InitialCount}, Current Count={CurrentCount}")]
	[ComVisible(false)]
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
	public class CountdownEvent : IDisposable
	{
		// Token: 0x06003514 RID: 13588 RVA: 0x000C462A File Offset: 0x000C282A
		public CountdownEvent(int initialCount)
		{
			if (initialCount < 0)
			{
				throw new ArgumentOutOfRangeException("initialCount");
			}
			this.m_initialCount = initialCount;
			this.m_currentCount = initialCount;
			this.m_event = new ManualResetEventSlim();
			if (initialCount == 0)
			{
				this.m_event.Set();
			}
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06003515 RID: 13589 RVA: 0x000C466C File Offset: 0x000C286C
		public int CurrentCount
		{
			get
			{
				int currentCount = this.m_currentCount;
				if (currentCount >= 0)
				{
					return currentCount;
				}
				return 0;
			}
		}

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06003516 RID: 13590 RVA: 0x000C4689 File Offset: 0x000C2889
		public int InitialCount
		{
			get
			{
				return this.m_initialCount;
			}
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06003517 RID: 13591 RVA: 0x000C4691 File Offset: 0x000C2891
		public bool IsSet
		{
			get
			{
				return this.m_currentCount <= 0;
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06003518 RID: 13592 RVA: 0x000C46A1 File Offset: 0x000C28A1
		public WaitHandle WaitHandle
		{
			get
			{
				this.ThrowIfDisposed();
				return this.m_event.WaitHandle;
			}
		}

		// Token: 0x06003519 RID: 13593 RVA: 0x000C46B4 File Offset: 0x000C28B4
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600351A RID: 13594 RVA: 0x000C46C3 File Offset: 0x000C28C3
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.m_event.Dispose();
				this.m_disposed = true;
			}
		}

		// Token: 0x0600351B RID: 13595 RVA: 0x000C46DC File Offset: 0x000C28DC
		public bool Signal()
		{
			this.ThrowIfDisposed();
			if (this.m_currentCount <= 0)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Invalid attempt made to decrement the event's count below zero."));
			}
			int num = Interlocked.Decrement(ref this.m_currentCount);
			if (num == 0)
			{
				this.m_event.Set();
				return true;
			}
			if (num < 0)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Invalid attempt made to decrement the event's count below zero."));
			}
			return false;
		}

		// Token: 0x0600351C RID: 13596 RVA: 0x000C473C File Offset: 0x000C293C
		public bool Signal(int signalCount)
		{
			if (signalCount <= 0)
			{
				throw new ArgumentOutOfRangeException("signalCount");
			}
			this.ThrowIfDisposed();
			SpinWait spinWait = default(SpinWait);
			int currentCount;
			for (;;)
			{
				currentCount = this.m_currentCount;
				if (currentCount < signalCount)
				{
					break;
				}
				if (Interlocked.CompareExchange(ref this.m_currentCount, currentCount - signalCount, currentCount) == currentCount)
				{
					goto IL_0055;
				}
				spinWait.SpinOnce();
			}
			throw new InvalidOperationException(Environment.GetResourceString("Invalid attempt made to decrement the event's count below zero."));
			IL_0055:
			if (currentCount == signalCount)
			{
				this.m_event.Set();
				return true;
			}
			return false;
		}

		// Token: 0x0600351D RID: 13597 RVA: 0x000C47B0 File Offset: 0x000C29B0
		public void AddCount()
		{
			this.AddCount(1);
		}

		// Token: 0x0600351E RID: 13598 RVA: 0x000C47B9 File Offset: 0x000C29B9
		public bool TryAddCount()
		{
			return this.TryAddCount(1);
		}

		// Token: 0x0600351F RID: 13599 RVA: 0x000C47C2 File Offset: 0x000C29C2
		public void AddCount(int signalCount)
		{
			if (!this.TryAddCount(signalCount))
			{
				throw new InvalidOperationException(Environment.GetResourceString("The event is already signaled and cannot be incremented."));
			}
		}

		// Token: 0x06003520 RID: 13600 RVA: 0x000C47E0 File Offset: 0x000C29E0
		public bool TryAddCount(int signalCount)
		{
			if (signalCount <= 0)
			{
				throw new ArgumentOutOfRangeException("signalCount");
			}
			this.ThrowIfDisposed();
			SpinWait spinWait = default(SpinWait);
			for (;;)
			{
				int currentCount = this.m_currentCount;
				if (currentCount <= 0)
				{
					break;
				}
				if (currentCount > 2147483647 - signalCount)
				{
					goto Block_3;
				}
				if (Interlocked.CompareExchange(ref this.m_currentCount, currentCount + signalCount, currentCount) == currentCount)
				{
					return true;
				}
				spinWait.SpinOnce();
			}
			return false;
			Block_3:
			throw new InvalidOperationException(Environment.GetResourceString("The increment operation would cause the CurrentCount to overflow."));
		}

		// Token: 0x06003521 RID: 13601 RVA: 0x000C484F File Offset: 0x000C2A4F
		public void Reset()
		{
			this.Reset(this.m_initialCount);
		}

		// Token: 0x06003522 RID: 13602 RVA: 0x000C4860 File Offset: 0x000C2A60
		public void Reset(int count)
		{
			this.ThrowIfDisposed();
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this.m_currentCount = count;
			this.m_initialCount = count;
			if (count == 0)
			{
				this.m_event.Set();
				return;
			}
			this.m_event.Reset();
		}

		// Token: 0x06003523 RID: 13603 RVA: 0x000C48AC File Offset: 0x000C2AAC
		public void Wait()
		{
			this.Wait(-1, default(CancellationToken));
		}

		// Token: 0x06003524 RID: 13604 RVA: 0x000C48CA File Offset: 0x000C2ACA
		public void Wait(CancellationToken cancellationToken)
		{
			this.Wait(-1, cancellationToken);
		}

		// Token: 0x06003525 RID: 13605 RVA: 0x000C48D8 File Offset: 0x000C2AD8
		public bool Wait(TimeSpan timeout)
		{
			long num = (long)timeout.TotalMilliseconds;
			if (num < -1L || num > 2147483647L)
			{
				throw new ArgumentOutOfRangeException("timeout");
			}
			return this.Wait((int)num, default(CancellationToken));
		}

		// Token: 0x06003526 RID: 13606 RVA: 0x000C4918 File Offset: 0x000C2B18
		public bool Wait(TimeSpan timeout, CancellationToken cancellationToken)
		{
			long num = (long)timeout.TotalMilliseconds;
			if (num < -1L || num > 2147483647L)
			{
				throw new ArgumentOutOfRangeException("timeout");
			}
			return this.Wait((int)num, cancellationToken);
		}

		// Token: 0x06003527 RID: 13607 RVA: 0x000C4950 File Offset: 0x000C2B50
		public bool Wait(int millisecondsTimeout)
		{
			return this.Wait(millisecondsTimeout, default(CancellationToken));
		}

		// Token: 0x06003528 RID: 13608 RVA: 0x000C4970 File Offset: 0x000C2B70
		public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken)
		{
			if (millisecondsTimeout < -1)
			{
				throw new ArgumentOutOfRangeException("millisecondsTimeout");
			}
			this.ThrowIfDisposed();
			cancellationToken.ThrowIfCancellationRequested();
			bool flag = this.IsSet;
			if (!flag)
			{
				flag = this.m_event.Wait(millisecondsTimeout, cancellationToken);
			}
			return flag;
		}

		// Token: 0x06003529 RID: 13609 RVA: 0x000C49B2 File Offset: 0x000C2BB2
		private void ThrowIfDisposed()
		{
			if (this.m_disposed)
			{
				throw new ObjectDisposedException("CountdownEvent");
			}
		}

		// Token: 0x04001C4F RID: 7247
		private int m_initialCount;

		// Token: 0x04001C50 RID: 7248
		private volatile int m_currentCount;

		// Token: 0x04001C51 RID: 7249
		private ManualResetEventSlim m_event;

		// Token: 0x04001C52 RID: 7250
		private volatile bool m_disposed;
	}
}
