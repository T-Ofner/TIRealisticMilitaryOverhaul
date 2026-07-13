using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x02000491 RID: 1169
	internal sealed class ThreadPoolWorkQueueThreadLocals
	{
		// Token: 0x06003727 RID: 14119 RVA: 0x000C9C1F File Offset: 0x000C7E1F
		public ThreadPoolWorkQueueThreadLocals(ThreadPoolWorkQueue tpq)
		{
			this.workQueue = tpq;
			this.workStealingQueue = new ThreadPoolWorkQueue.WorkStealingQueue();
			ThreadPoolWorkQueue.allThreadQueues.Add(this.workStealingQueue);
		}

		// Token: 0x06003728 RID: 14120 RVA: 0x000C9C60 File Offset: 0x000C7E60
		[SecurityCritical]
		private void CleanUp()
		{
			if (this.workStealingQueue != null)
			{
				if (this.workQueue != null)
				{
					bool flag = false;
					while (!flag)
					{
						try
						{
						}
						finally
						{
							IThreadPoolWorkItem threadPoolWorkItem = null;
							if (this.workStealingQueue.LocalPop(out threadPoolWorkItem))
							{
								this.workQueue.Enqueue(threadPoolWorkItem, true);
							}
							else
							{
								flag = true;
							}
						}
					}
				}
				ThreadPoolWorkQueue.allThreadQueues.Remove(this.workStealingQueue);
			}
		}

		// Token: 0x06003729 RID: 14121 RVA: 0x000C9CCC File Offset: 0x000C7ECC
		[SecuritySafeCritical]
		~ThreadPoolWorkQueueThreadLocals()
		{
			if (!Environment.HasShutdownStarted && !AppDomain.CurrentDomain.IsFinalizingForUnload())
			{
				this.CleanUp();
			}
		}

		// Token: 0x04001D00 RID: 7424
		[ThreadStatic]
		[SecurityCritical]
		public static ThreadPoolWorkQueueThreadLocals threadLocals;

		// Token: 0x04001D01 RID: 7425
		public readonly ThreadPoolWorkQueue workQueue;

		// Token: 0x04001D02 RID: 7426
		public readonly ThreadPoolWorkQueue.WorkStealingQueue workStealingQueue;

		// Token: 0x04001D03 RID: 7427
		public readonly Random random = new Random(Thread.CurrentThread.ManagedThreadId);
	}
}
