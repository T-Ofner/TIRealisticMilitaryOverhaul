using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000500 RID: 1280
	internal class SystemThreadingTasks_TaskDebugView
	{
		// Token: 0x06003B01 RID: 15105 RVA: 0x000D6363 File Offset: 0x000D4563
		public SystemThreadingTasks_TaskDebugView(Task task)
		{
			this.m_task = task;
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06003B02 RID: 15106 RVA: 0x000D6372 File Offset: 0x000D4572
		public object AsyncState
		{
			get
			{
				return this.m_task.AsyncState;
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06003B03 RID: 15107 RVA: 0x000D637F File Offset: 0x000D457F
		public TaskCreationOptions CreationOptions
		{
			get
			{
				return this.m_task.CreationOptions;
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06003B04 RID: 15108 RVA: 0x000D638C File Offset: 0x000D458C
		public Exception Exception
		{
			get
			{
				return this.m_task.Exception;
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06003B05 RID: 15109 RVA: 0x000D6399 File Offset: 0x000D4599
		public int Id
		{
			get
			{
				return this.m_task.Id;
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06003B06 RID: 15110 RVA: 0x000D63A8 File Offset: 0x000D45A8
		public bool CancellationPending
		{
			get
			{
				return this.m_task.Status == TaskStatus.WaitingToRun && this.m_task.CancellationToken.IsCancellationRequested;
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06003B07 RID: 15111 RVA: 0x000D63D8 File Offset: 0x000D45D8
		public TaskStatus Status
		{
			get
			{
				return this.m_task.Status;
			}
		}

		// Token: 0x04001EB9 RID: 7865
		private Task m_task;
	}
}
