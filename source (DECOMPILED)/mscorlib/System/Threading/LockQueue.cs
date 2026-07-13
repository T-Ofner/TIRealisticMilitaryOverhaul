using System;

namespace System.Threading
{
	// Token: 0x020004A6 RID: 1190
	internal class LockQueue
	{
		// Token: 0x060037DA RID: 14298 RVA: 0x000CB0EA File Offset: 0x000C92EA
		public LockQueue(ReaderWriterLock rwlock)
		{
			this.rwlock = rwlock;
		}

		// Token: 0x060037DB RID: 14299 RVA: 0x000CB0FC File Offset: 0x000C92FC
		public bool Wait(int timeout)
		{
			bool flag = false;
			bool flag3;
			try
			{
				lock (this)
				{
					this.lockCount++;
					Monitor.Exit(this.rwlock);
					flag = true;
					flag3 = Monitor.Wait(this, timeout);
				}
			}
			finally
			{
				if (flag)
				{
					Monitor.Enter(this.rwlock);
					this.lockCount--;
				}
			}
			return flag3;
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x060037DC RID: 14300 RVA: 0x000CB180 File Offset: 0x000C9380
		public bool IsEmpty
		{
			get
			{
				bool flag2;
				lock (this)
				{
					flag2 = this.lockCount == 0;
				}
				return flag2;
			}
		}

		// Token: 0x060037DD RID: 14301 RVA: 0x000CB1C0 File Offset: 0x000C93C0
		public void Pulse()
		{
			lock (this)
			{
				Monitor.Pulse(this);
			}
		}

		// Token: 0x04001D44 RID: 7492
		private ReaderWriterLock rwlock;

		// Token: 0x04001D45 RID: 7493
		private int lockCount;
	}
}
