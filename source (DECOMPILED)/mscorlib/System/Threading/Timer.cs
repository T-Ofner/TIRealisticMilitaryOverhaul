using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Threading
{
	// Token: 0x020004AE RID: 1198
	[ComVisible(true)]
	public sealed class Timer : MarshalByRefObject, IDisposable
	{
		// Token: 0x06003828 RID: 14376 RVA: 0x000CC0D7 File Offset: 0x000CA2D7
		public Timer(TimerCallback callback, object state, int dueTime, int period)
		{
			this.Init(callback, state, (long)dueTime, (long)period);
		}

		// Token: 0x06003829 RID: 14377 RVA: 0x000CC0EC File Offset: 0x000CA2EC
		public Timer(TimerCallback callback, object state, long dueTime, long period)
		{
			this.Init(callback, state, dueTime, period);
		}

		// Token: 0x0600382A RID: 14378 RVA: 0x000CC0FF File Offset: 0x000CA2FF
		public Timer(TimerCallback callback, object state, TimeSpan dueTime, TimeSpan period)
		{
			this.Init(callback, state, (long)dueTime.TotalMilliseconds, (long)period.TotalMilliseconds);
		}

		// Token: 0x0600382B RID: 14379 RVA: 0x000CC120 File Offset: 0x000CA320
		[CLSCompliant(false)]
		public Timer(TimerCallback callback, object state, uint dueTime, uint period)
		{
			long num = (long)((dueTime == uint.MaxValue) ? ulong.MaxValue : ((ulong)dueTime));
			long num2 = (long)((period == uint.MaxValue) ? ulong.MaxValue : ((ulong)period));
			this.Init(callback, state, num, num2);
		}

		// Token: 0x0600382C RID: 14380 RVA: 0x000CC155 File Offset: 0x000CA355
		public Timer(TimerCallback callback)
		{
			this.Init(callback, this, -1L, -1L);
		}

		// Token: 0x0600382D RID: 14381 RVA: 0x000CC169 File Offset: 0x000CA369
		private void Init(TimerCallback callback, object state, long dueTime, long period)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			this.callback = callback;
			this.state = state;
			this.Change(dueTime, period, true);
		}

		// Token: 0x0600382E RID: 14382 RVA: 0x000CC192 File Offset: 0x000CA392
		public bool Change(int dueTime, int period)
		{
			return this.Change((long)dueTime, (long)period, false);
		}

		// Token: 0x0600382F RID: 14383 RVA: 0x000CC19F File Offset: 0x000CA39F
		public bool Change(TimeSpan dueTime, TimeSpan period)
		{
			return this.Change((long)dueTime.TotalMilliseconds, (long)period.TotalMilliseconds, false);
		}

		// Token: 0x06003830 RID: 14384 RVA: 0x000CC1B8 File Offset: 0x000CA3B8
		[CLSCompliant(false)]
		public bool Change(uint dueTime, uint period)
		{
			long num = (long)((dueTime == uint.MaxValue) ? ulong.MaxValue : ((ulong)dueTime));
			long num2 = (long)((period == uint.MaxValue) ? ulong.MaxValue : ((ulong)period));
			return this.Change(num, num2, false);
		}

		// Token: 0x06003831 RID: 14385 RVA: 0x000CC1E4 File Offset: 0x000CA3E4
		public void Dispose()
		{
			if (this.disposed)
			{
				return;
			}
			this.disposed = true;
			Timer.scheduler.Remove(this);
		}

		// Token: 0x06003832 RID: 14386 RVA: 0x000CC201 File Offset: 0x000CA401
		public bool Change(long dueTime, long period)
		{
			return this.Change(dueTime, period, false);
		}

		// Token: 0x06003833 RID: 14387 RVA: 0x000CC20C File Offset: 0x000CA40C
		private bool Change(long dueTime, long period, bool first)
		{
			if (dueTime > (long)((ulong)(-2)))
			{
				throw new ArgumentOutOfRangeException("dueTime", "Due time too large");
			}
			if (period > (long)((ulong)(-2)))
			{
				throw new ArgumentOutOfRangeException("period", "Period too large");
			}
			if (dueTime < -1L)
			{
				throw new ArgumentOutOfRangeException("dueTime");
			}
			if (period < -1L)
			{
				throw new ArgumentOutOfRangeException("period");
			}
			if (this.disposed)
			{
				throw new ObjectDisposedException(null, Environment.GetResourceString("Cannot access a disposed object."));
			}
			this.due_time_ms = dueTime;
			this.period_ms = period;
			long num;
			if (dueTime == 0L)
			{
				num = 0L;
			}
			else if (dueTime < 0L)
			{
				num = long.MaxValue;
				if (first)
				{
					this.next_run = num;
					return true;
				}
			}
			else
			{
				num = dueTime * 10000L + Timer.GetTimeMonotonic();
			}
			Timer.scheduler.Change(this, num);
			return true;
		}

		// Token: 0x06003834 RID: 14388 RVA: 0x000CC2CB File Offset: 0x000CA4CB
		public bool Dispose(WaitHandle notifyObject)
		{
			if (notifyObject == null)
			{
				throw new ArgumentNullException("notifyObject");
			}
			this.Dispose();
			NativeEventCalls.SetEvent(notifyObject.SafeWaitHandle);
			return true;
		}

		// Token: 0x06003835 RID: 14389 RVA: 0x00002194 File Offset: 0x00000394
		internal void KeepRootedWhileScheduled()
		{
		}

		// Token: 0x06003836 RID: 14390
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern long GetTimeMonotonic();

		// Token: 0x04001D86 RID: 7558
		private static readonly Timer.Scheduler scheduler = Timer.Scheduler.Instance;

		// Token: 0x04001D87 RID: 7559
		private TimerCallback callback;

		// Token: 0x04001D88 RID: 7560
		private object state;

		// Token: 0x04001D89 RID: 7561
		private long due_time_ms;

		// Token: 0x04001D8A RID: 7562
		private long period_ms;

		// Token: 0x04001D8B RID: 7563
		private long next_run;

		// Token: 0x04001D8C RID: 7564
		private bool disposed;

		// Token: 0x04001D8D RID: 7565
		private const long MaxValue = 4294967294L;

		// Token: 0x020004AF RID: 1199
		private sealed class TimerComparer : IComparer
		{
			// Token: 0x06003838 RID: 14392 RVA: 0x000CC2FC File Offset: 0x000CA4FC
			public int Compare(object x, object y)
			{
				Timer timer = x as Timer;
				if (timer == null)
				{
					return -1;
				}
				Timer timer2 = y as Timer;
				if (timer2 == null)
				{
					return 1;
				}
				long num = timer.next_run - timer2.next_run;
				if (num == 0L)
				{
					if (x != y)
					{
						return -1;
					}
					return 0;
				}
				else
				{
					if (num <= 0L)
					{
						return -1;
					}
					return 1;
				}
			}
		}

		// Token: 0x020004B0 RID: 1200
		private sealed class Scheduler
		{
			// Token: 0x1700093A RID: 2362
			// (get) Token: 0x0600383B RID: 14395 RVA: 0x000CC34E File Offset: 0x000CA54E
			public static Timer.Scheduler Instance
			{
				get
				{
					return Timer.Scheduler.instance;
				}
			}

			// Token: 0x0600383C RID: 14396 RVA: 0x000CC358 File Offset: 0x000CA558
			private Scheduler()
			{
				this.changed = new ManualResetEvent(false);
				this.list = new SortedList(new Timer.TimerComparer(), 1024);
				new Thread(new ThreadStart(this.SchedulerThread))
				{
					IsBackground = true
				}.Start();
			}

			// Token: 0x0600383D RID: 14397 RVA: 0x000CC3AC File Offset: 0x000CA5AC
			public void Remove(Timer timer)
			{
				if (timer.next_run == 0L || timer.next_run == 9223372036854775807L)
				{
					return;
				}
				lock (this)
				{
					this.InternalRemove(timer);
				}
			}

			// Token: 0x0600383E RID: 14398 RVA: 0x000CC404 File Offset: 0x000CA604
			public void Change(Timer timer, long new_next_run)
			{
				bool flag = false;
				lock (this)
				{
					this.InternalRemove(timer);
					if (new_next_run == 9223372036854775807L)
					{
						timer.next_run = new_next_run;
						return;
					}
					if (!timer.disposed)
					{
						timer.next_run = new_next_run;
						this.Add(timer);
						flag = this.list.GetByIndex(0) == timer;
					}
				}
				if (flag)
				{
					this.changed.Set();
				}
			}

			// Token: 0x0600383F RID: 14399 RVA: 0x000CC490 File Offset: 0x000CA690
			private int FindByDueTime(long nr)
			{
				int i = 0;
				int num = this.list.Count - 1;
				if (num < 0)
				{
					return -1;
				}
				if (num < 20)
				{
					while (i <= num)
					{
						Timer timer = (Timer)this.list.GetByIndex(i);
						if (timer.next_run == nr)
						{
							return i;
						}
						if (timer.next_run > nr)
						{
							return -1;
						}
						i++;
					}
					return -1;
				}
				while (i <= num)
				{
					int num2 = i + (num - i >> 1);
					Timer timer2 = (Timer)this.list.GetByIndex(num2);
					if (nr == timer2.next_run)
					{
						return num2;
					}
					if (nr > timer2.next_run)
					{
						i = num2 + 1;
					}
					else
					{
						num = num2 - 1;
					}
				}
				return -1;
			}

			// Token: 0x06003840 RID: 14400 RVA: 0x000CC52C File Offset: 0x000CA72C
			private void Add(Timer timer)
			{
				int num = this.FindByDueTime(timer.next_run);
				if (num != -1)
				{
					bool flag = long.MaxValue - timer.next_run > 20000L;
					do
					{
						num++;
						if (flag)
						{
							timer.next_run += 1L;
						}
						else
						{
							timer.next_run -= 1L;
						}
					}
					while (num < this.list.Count && ((Timer)this.list.GetByIndex(num)).next_run == timer.next_run);
				}
				this.list.Add(timer, timer);
			}

			// Token: 0x06003841 RID: 14401 RVA: 0x000CC5C8 File Offset: 0x000CA7C8
			private int InternalRemove(Timer timer)
			{
				int num = this.list.IndexOfKey(timer);
				if (num >= 0)
				{
					this.list.RemoveAt(num);
				}
				return num;
			}

			// Token: 0x06003842 RID: 14402 RVA: 0x000CC5F4 File Offset: 0x000CA7F4
			private static void TimerCB(object o)
			{
				Timer timer = (Timer)o;
				timer.callback(timer.state);
			}

			// Token: 0x06003843 RID: 14403 RVA: 0x000CC61C File Offset: 0x000CA81C
			private void SchedulerThread()
			{
				Thread.CurrentThread.Name = "Timer-Scheduler";
				List<Timer> list = new List<Timer>(512);
				for (;;)
				{
					int num = -1;
					long timeMonotonic = Timer.GetTimeMonotonic();
					lock (this)
					{
						this.changed.Reset();
						int num2 = this.list.Count;
						for (int i = 0; i < num2; i++)
						{
							Timer timer = (Timer)this.list.GetByIndex(i);
							if (timer.next_run > timeMonotonic)
							{
								break;
							}
							this.list.RemoveAt(i);
							num2--;
							i--;
							ThreadPool.UnsafeQueueUserWorkItem(new WaitCallback(Timer.Scheduler.TimerCB), timer);
							long period_ms = timer.period_ms;
							long due_time_ms = timer.due_time_ms;
							if (period_ms == -1L || ((period_ms == 0L || period_ms == -1L) && due_time_ms != -1L))
							{
								timer.next_run = long.MaxValue;
							}
							else
							{
								timer.next_run = Timer.GetTimeMonotonic() + 10000L * timer.period_ms;
								list.Add(timer);
							}
						}
						num2 = list.Count;
						for (int i = 0; i < num2; i++)
						{
							Timer timer2 = list[i];
							this.Add(timer2);
						}
						list.Clear();
						this.ShrinkIfNeeded(list, 512);
						int capacity = this.list.Capacity;
						num2 = this.list.Count;
						if (capacity > 1024 && num2 > 0 && capacity / num2 > 3)
						{
							this.list.Capacity = num2 * 2;
						}
						long num3 = long.MaxValue;
						if (this.list.Count > 0)
						{
							num3 = ((Timer)this.list.GetByIndex(0)).next_run;
						}
						num = -1;
						if (num3 != 9223372036854775807L)
						{
							long num4 = (num3 - Timer.GetTimeMonotonic()) / 10000L;
							if (num4 > 2147483647L)
							{
								num = 2147483646;
							}
							else
							{
								num = (int)num4;
								if (num < 0)
								{
									num = 0;
								}
							}
						}
					}
					this.changed.WaitOne(num);
				}
			}

			// Token: 0x06003844 RID: 14404 RVA: 0x000CC864 File Offset: 0x000CAA64
			private void ShrinkIfNeeded(List<Timer> list, int initial)
			{
				int capacity = list.Capacity;
				int count = list.Count;
				if (capacity > initial && count > 0 && capacity / count > 3)
				{
					list.Capacity = count * 2;
				}
			}

			// Token: 0x04001D8E RID: 7566
			private static Timer.Scheduler instance = new Timer.Scheduler();

			// Token: 0x04001D8F RID: 7567
			private SortedList list;

			// Token: 0x04001D90 RID: 7568
			private ManualResetEvent changed;
		}
	}
}
