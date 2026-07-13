using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Threading
{
	// Token: 0x0200045A RID: 1114
	[DebuggerDisplay("Set = {IsSet}")]
	[ComVisible(false)]
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
	public class ManualResetEventSlim : IDisposable
	{
		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06003532 RID: 13618 RVA: 0x000C4B4F File Offset: 0x000C2D4F
		public WaitHandle WaitHandle
		{
			get
			{
				this.ThrowIfDisposed();
				if (this.m_eventObj == null)
				{
					this.LazyInitializeEvent();
				}
				return this.m_eventObj;
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06003533 RID: 13619 RVA: 0x000C4B70 File Offset: 0x000C2D70
		// (set) Token: 0x06003534 RID: 13620 RVA: 0x000C4B87 File Offset: 0x000C2D87
		public bool IsSet
		{
			get
			{
				return ManualResetEventSlim.ExtractStatePortion(this.m_combinedState, int.MinValue) != 0;
			}
			private set
			{
				this.UpdateStateAtomically((value ? 1 : 0) << 31, int.MinValue);
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06003535 RID: 13621 RVA: 0x000C4B9E File Offset: 0x000C2D9E
		// (set) Token: 0x06003536 RID: 13622 RVA: 0x000C4BB4 File Offset: 0x000C2DB4
		public int SpinCount
		{
			get
			{
				return ManualResetEventSlim.ExtractStatePortionAndShiftRight(this.m_combinedState, 1073217536, 19);
			}
			private set
			{
				this.m_combinedState = (this.m_combinedState & -1073217537) | (value << 19);
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06003537 RID: 13623 RVA: 0x000C4BD1 File Offset: 0x000C2DD1
		// (set) Token: 0x06003538 RID: 13624 RVA: 0x000C4BE6 File Offset: 0x000C2DE6
		private int Waiters
		{
			get
			{
				return ManualResetEventSlim.ExtractStatePortionAndShiftRight(this.m_combinedState, 524287, 0);
			}
			set
			{
				if (value >= 524287)
				{
					throw new InvalidOperationException(string.Format(Environment.GetResourceString("There are too many threads currently waiting on the event. A maximum of {0} waiting threads are supported."), 524287));
				}
				this.UpdateStateAtomically(value, 524287);
			}
		}

		// Token: 0x06003539 RID: 13625 RVA: 0x000C4C1B File Offset: 0x000C2E1B
		public ManualResetEventSlim()
			: this(false)
		{
		}

		// Token: 0x0600353A RID: 13626 RVA: 0x000C4C24 File Offset: 0x000C2E24
		public ManualResetEventSlim(bool initialState)
		{
			this.Initialize(initialState, 10);
		}

		// Token: 0x0600353B RID: 13627 RVA: 0x000C4C38 File Offset: 0x000C2E38
		public ManualResetEventSlim(bool initialState, int spinCount)
		{
			if (spinCount < 0)
			{
				throw new ArgumentOutOfRangeException("spinCount");
			}
			if (spinCount > 2047)
			{
				throw new ArgumentOutOfRangeException("spinCount", string.Format(Environment.GetResourceString("The spinCount argument must be in the range 0 to {0}, inclusive."), 2047));
			}
			this.Initialize(initialState, spinCount);
		}

		// Token: 0x0600353C RID: 13628 RVA: 0x000C4C8E File Offset: 0x000C2E8E
		private void Initialize(bool initialState, int spinCount)
		{
			this.m_combinedState = (initialState ? int.MinValue : 0);
			this.SpinCount = (PlatformHelper.IsSingleProcessor ? 1 : spinCount);
		}

		// Token: 0x0600353D RID: 13629 RVA: 0x000C4CB4 File Offset: 0x000C2EB4
		private void EnsureLockObjectCreated()
		{
			if (this.m_lock != null)
			{
				return;
			}
			object obj = new object();
			Interlocked.CompareExchange(ref this.m_lock, obj, null);
		}

		// Token: 0x0600353E RID: 13630 RVA: 0x000C4CE0 File Offset: 0x000C2EE0
		private bool LazyInitializeEvent()
		{
			bool isSet = this.IsSet;
			ManualResetEvent manualResetEvent = new ManualResetEvent(isSet);
			if (Interlocked.CompareExchange<ManualResetEvent>(ref this.m_eventObj, manualResetEvent, null) != null)
			{
				manualResetEvent.Close();
				return false;
			}
			if (this.IsSet != isSet)
			{
				ManualResetEvent manualResetEvent2 = manualResetEvent;
				lock (manualResetEvent2)
				{
					if (this.m_eventObj == manualResetEvent)
					{
						manualResetEvent.Set();
					}
				}
			}
			return true;
		}

		// Token: 0x0600353F RID: 13631 RVA: 0x000C4D58 File Offset: 0x000C2F58
		public void Set()
		{
			this.Set(false);
		}

		// Token: 0x06003540 RID: 13632 RVA: 0x000C4D64 File Offset: 0x000C2F64
		private void Set(bool duringCancellation)
		{
			this.IsSet = true;
			if (this.Waiters > 0)
			{
				object @lock = this.m_lock;
				lock (@lock)
				{
					Monitor.PulseAll(this.m_lock);
				}
			}
			ManualResetEvent eventObj = this.m_eventObj;
			if (eventObj != null && !duringCancellation)
			{
				ManualResetEvent manualResetEvent = eventObj;
				lock (manualResetEvent)
				{
					if (this.m_eventObj != null)
					{
						this.m_eventObj.Set();
					}
				}
			}
		}

		// Token: 0x06003541 RID: 13633 RVA: 0x000C4E08 File Offset: 0x000C3008
		public void Reset()
		{
			this.ThrowIfDisposed();
			if (this.m_eventObj != null)
			{
				this.m_eventObj.Reset();
			}
			this.IsSet = false;
		}

		// Token: 0x06003542 RID: 13634 RVA: 0x000C4E30 File Offset: 0x000C3030
		public void Wait()
		{
			this.Wait(-1, default(CancellationToken));
		}

		// Token: 0x06003543 RID: 13635 RVA: 0x000C4E4E File Offset: 0x000C304E
		public void Wait(CancellationToken cancellationToken)
		{
			this.Wait(-1, cancellationToken);
		}

		// Token: 0x06003544 RID: 13636 RVA: 0x000C4E5C File Offset: 0x000C305C
		public bool Wait(TimeSpan timeout)
		{
			long num = (long)timeout.TotalMilliseconds;
			if (num < -1L || num > 2147483647L)
			{
				throw new ArgumentOutOfRangeException("timeout");
			}
			return this.Wait((int)num, default(CancellationToken));
		}

		// Token: 0x06003545 RID: 13637 RVA: 0x000C4E9C File Offset: 0x000C309C
		public bool Wait(TimeSpan timeout, CancellationToken cancellationToken)
		{
			long num = (long)timeout.TotalMilliseconds;
			if (num < -1L || num > 2147483647L)
			{
				throw new ArgumentOutOfRangeException("timeout");
			}
			return this.Wait((int)num, cancellationToken);
		}

		// Token: 0x06003546 RID: 13638 RVA: 0x000C4ED4 File Offset: 0x000C30D4
		public bool Wait(int millisecondsTimeout)
		{
			return this.Wait(millisecondsTimeout, default(CancellationToken));
		}

		// Token: 0x06003547 RID: 13639 RVA: 0x000C4EF4 File Offset: 0x000C30F4
		public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken)
		{
			this.ThrowIfDisposed();
			cancellationToken.ThrowIfCancellationRequested();
			if (millisecondsTimeout < -1)
			{
				throw new ArgumentOutOfRangeException("millisecondsTimeout");
			}
			if (!this.IsSet)
			{
				if (millisecondsTimeout == 0)
				{
					return false;
				}
				uint num = 0U;
				bool flag = false;
				int num2 = millisecondsTimeout;
				if (millisecondsTimeout != -1)
				{
					num = TimeoutHelper.GetTime();
					flag = true;
				}
				int num3 = 10;
				int num4 = 5;
				int num5 = 20;
				int spinCount = this.SpinCount;
				for (int i = 0; i < spinCount; i++)
				{
					if (this.IsSet)
					{
						return true;
					}
					if (i < num3)
					{
						if (i == num3 / 2)
						{
							Thread.Yield();
						}
						else
						{
							Thread.SpinWait(PlatformHelper.ProcessorCount * (4 << i));
						}
					}
					else if (i % num5 == 0)
					{
						Thread.Sleep(1);
					}
					else if (i % num4 == 0)
					{
						Thread.Sleep(0);
					}
					else
					{
						Thread.Yield();
					}
					if (i >= 100 && i % 10 == 0)
					{
						cancellationToken.ThrowIfCancellationRequested();
					}
				}
				this.EnsureLockObjectCreated();
				using (cancellationToken.InternalRegisterWithoutEC(ManualResetEventSlim.s_cancellationTokenCallback, this))
				{
					object @lock = this.m_lock;
					lock (@lock)
					{
						while (!this.IsSet)
						{
							cancellationToken.ThrowIfCancellationRequested();
							if (flag)
							{
								num2 = TimeoutHelper.UpdateTimeOut(num, millisecondsTimeout);
								if (num2 <= 0)
								{
									return false;
								}
							}
							this.Waiters++;
							if (this.IsSet)
							{
								int waiters = this.Waiters;
								this.Waiters = waiters - 1;
								return true;
							}
							try
							{
								if (!Monitor.Wait(this.m_lock, num2))
								{
									return false;
								}
							}
							finally
							{
								this.Waiters--;
							}
						}
					}
				}
				return true;
			}
			return true;
		}

		// Token: 0x06003548 RID: 13640 RVA: 0x000C50B8 File Offset: 0x000C32B8
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06003549 RID: 13641 RVA: 0x000C50C8 File Offset: 0x000C32C8
		protected virtual void Dispose(bool disposing)
		{
			if ((this.m_combinedState & 1073741824) != 0)
			{
				return;
			}
			this.m_combinedState |= 1073741824;
			if (disposing)
			{
				ManualResetEvent eventObj = this.m_eventObj;
				if (eventObj != null)
				{
					ManualResetEvent manualResetEvent = eventObj;
					lock (manualResetEvent)
					{
						eventObj.Close();
						this.m_eventObj = null;
					}
				}
			}
		}

		// Token: 0x0600354A RID: 13642 RVA: 0x000C5144 File Offset: 0x000C3344
		private void ThrowIfDisposed()
		{
			if ((this.m_combinedState & 1073741824) != 0)
			{
				throw new ObjectDisposedException(Environment.GetResourceString("The event has been disposed."));
			}
		}

		// Token: 0x0600354B RID: 13643 RVA: 0x000C5168 File Offset: 0x000C3368
		private static void CancellationTokenCallback(object obj)
		{
			ManualResetEventSlim manualResetEventSlim = obj as ManualResetEventSlim;
			object @lock = manualResetEventSlim.m_lock;
			lock (@lock)
			{
				Monitor.PulseAll(manualResetEventSlim.m_lock);
			}
		}

		// Token: 0x0600354C RID: 13644 RVA: 0x000C51B8 File Offset: 0x000C33B8
		private void UpdateStateAtomically(int newBits, int updateBitsMask)
		{
			SpinWait spinWait = default(SpinWait);
			for (;;)
			{
				int combinedState = this.m_combinedState;
				int num = (combinedState & ~updateBitsMask) | newBits;
				if (Interlocked.CompareExchange(ref this.m_combinedState, num, combinedState) == combinedState)
				{
					break;
				}
				spinWait.SpinOnce();
			}
		}

		// Token: 0x0600354D RID: 13645 RVA: 0x000C51F6 File Offset: 0x000C33F6
		private static int ExtractStatePortionAndShiftRight(int state, int mask, int rightBitShiftCount)
		{
			return (int)((uint)(state & mask) >> rightBitShiftCount);
		}

		// Token: 0x0600354E RID: 13646 RVA: 0x000C5200 File Offset: 0x000C3400
		private static int ExtractStatePortion(int state, int mask)
		{
			return state & mask;
		}

		// Token: 0x04001C58 RID: 7256
		private const int DEFAULT_SPIN_SP = 1;

		// Token: 0x04001C59 RID: 7257
		private const int DEFAULT_SPIN_MP = 10;

		// Token: 0x04001C5A RID: 7258
		private volatile object m_lock;

		// Token: 0x04001C5B RID: 7259
		private volatile ManualResetEvent m_eventObj;

		// Token: 0x04001C5C RID: 7260
		private volatile int m_combinedState;

		// Token: 0x04001C5D RID: 7261
		private const int SignalledState_BitMask = -2147483648;

		// Token: 0x04001C5E RID: 7262
		private const int SignalledState_ShiftCount = 31;

		// Token: 0x04001C5F RID: 7263
		private const int Dispose_BitMask = 1073741824;

		// Token: 0x04001C60 RID: 7264
		private const int SpinCountState_BitMask = 1073217536;

		// Token: 0x04001C61 RID: 7265
		private const int SpinCountState_ShiftCount = 19;

		// Token: 0x04001C62 RID: 7266
		private const int SpinCountState_MaxValue = 2047;

		// Token: 0x04001C63 RID: 7267
		private const int NumWaitersState_BitMask = 524287;

		// Token: 0x04001C64 RID: 7268
		private const int NumWaitersState_ShiftCount = 0;

		// Token: 0x04001C65 RID: 7269
		private const int NumWaitersState_MaxValue = 524287;

		// Token: 0x04001C66 RID: 7270
		private static Action<object> s_cancellationTokenCallback = new Action<object>(ManualResetEventSlim.CancellationTokenCallback);
	}
}
