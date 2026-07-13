using System;

namespace System.Threading.Tasks
{
	// Token: 0x020004C6 RID: 1222
	internal class SystemThreadingTasks_FutureDebugView<TResult>
	{
		// Token: 0x06003903 RID: 14595 RVA: 0x000CDED8 File Offset: 0x000CC0D8
		public SystemThreadingTasks_FutureDebugView(Task<TResult> task)
		{
			this.m_task = task;
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06003904 RID: 14596 RVA: 0x000CDEE8 File Offset: 0x000CC0E8
		public TResult Result
		{
			get
			{
				if (this.m_task.Status != TaskStatus.RanToCompletion)
				{
					return default(TResult);
				}
				return this.m_task.Result;
			}
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06003905 RID: 14597 RVA: 0x000CDF18 File Offset: 0x000CC118
		public object AsyncState
		{
			get
			{
				return this.m_task.AsyncState;
			}
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06003906 RID: 14598 RVA: 0x000CDF25 File Offset: 0x000CC125
		public TaskCreationOptions CreationOptions
		{
			get
			{
				return this.m_task.CreationOptions;
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06003907 RID: 14599 RVA: 0x000CDF32 File Offset: 0x000CC132
		public Exception Exception
		{
			get
			{
				return this.m_task.Exception;
			}
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06003908 RID: 14600 RVA: 0x000CDF3F File Offset: 0x000CC13F
		public int Id
		{
			get
			{
				return this.m_task.Id;
			}
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x06003909 RID: 14601 RVA: 0x000CDF4C File Offset: 0x000CC14C
		public bool CancellationPending
		{
			get
			{
				return this.m_task.Status == TaskStatus.WaitingToRun && this.m_task.CancellationToken.IsCancellationRequested;
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x0600390A RID: 14602 RVA: 0x000CDF7C File Offset: 0x000CC17C
		public TaskStatus Status
		{
			get
			{
				return this.m_task.Status;
			}
		}

		// Token: 0x04001DCF RID: 7631
		private Task<TResult> m_task;
	}
}
