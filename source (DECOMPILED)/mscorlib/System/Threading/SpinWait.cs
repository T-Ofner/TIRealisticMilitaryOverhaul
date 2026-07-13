using System;
using System.Security.Permissions;

namespace System.Threading
{
	// Token: 0x02000460 RID: 1120
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
	public struct SpinWait
	{
		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06003585 RID: 13701 RVA: 0x000C6337 File Offset: 0x000C4537
		public int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06003586 RID: 13702 RVA: 0x000C633F File Offset: 0x000C453F
		public bool NextSpinWillYield
		{
			get
			{
				return this.m_count > 10 || PlatformHelper.IsSingleProcessor;
			}
		}

		// Token: 0x06003587 RID: 13703 RVA: 0x000C6354 File Offset: 0x000C4554
		public void SpinOnce()
		{
			if (this.NextSpinWillYield)
			{
				int num = ((this.m_count >= 10) ? (this.m_count - 10) : this.m_count);
				if (num % 20 == 19)
				{
					Thread.Sleep(1);
				}
				else if (num % 5 == 4)
				{
					Thread.Sleep(0);
				}
				else
				{
					Thread.Yield();
				}
			}
			else
			{
				Thread.SpinWait(4 << this.m_count);
			}
			this.m_count = ((this.m_count == int.MaxValue) ? 10 : (this.m_count + 1));
		}

		// Token: 0x06003588 RID: 13704 RVA: 0x000C63DA File Offset: 0x000C45DA
		public void Reset()
		{
			this.m_count = 0;
		}

		// Token: 0x06003589 RID: 13705 RVA: 0x000C63E3 File Offset: 0x000C45E3
		public static void SpinUntil(Func<bool> condition)
		{
			SpinWait.SpinUntil(condition, -1);
		}

		// Token: 0x0600358A RID: 13706 RVA: 0x000C63F0 File Offset: 0x000C45F0
		public static bool SpinUntil(Func<bool> condition, TimeSpan timeout)
		{
			long num = (long)timeout.TotalMilliseconds;
			if (num < -1L || num > 2147483647L)
			{
				throw new ArgumentOutOfRangeException("timeout", timeout, Environment.GetResourceString("The timeout must represent a value between -1 and Int32.MaxValue, inclusive."));
			}
			return SpinWait.SpinUntil(condition, (int)timeout.TotalMilliseconds);
		}

		// Token: 0x0600358B RID: 13707 RVA: 0x000C6440 File Offset: 0x000C4640
		public static bool SpinUntil(Func<bool> condition, int millisecondsTimeout)
		{
			if (millisecondsTimeout < -1)
			{
				throw new ArgumentOutOfRangeException("millisecondsTimeout", millisecondsTimeout, Environment.GetResourceString("The timeout must represent a value between -1 and Int32.MaxValue, inclusive."));
			}
			if (condition == null)
			{
				throw new ArgumentNullException("condition", Environment.GetResourceString("The condition argument is null."));
			}
			uint num = 0U;
			if (millisecondsTimeout != 0 && millisecondsTimeout != -1)
			{
				num = TimeoutHelper.GetTime();
			}
			SpinWait spinWait = default(SpinWait);
			while (!condition())
			{
				if (millisecondsTimeout == 0)
				{
					return false;
				}
				spinWait.SpinOnce();
				if (millisecondsTimeout != -1 && spinWait.NextSpinWillYield && (long)millisecondsTimeout <= (long)((ulong)(TimeoutHelper.GetTime() - num)))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04001C89 RID: 7305
		internal const int YIELD_THRESHOLD = 10;

		// Token: 0x04001C8A RID: 7306
		internal const int SLEEP_0_EVERY_HOW_MANY_TIMES = 5;

		// Token: 0x04001C8B RID: 7307
		internal const int SLEEP_1_EVERY_HOW_MANY_TIMES = 20;

		// Token: 0x04001C8C RID: 7308
		private int m_count;
	}
}
