using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Security.Permissions;

namespace System.Threading.Tasks
{
	// Token: 0x0200050C RID: 1292
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
	public class TaskCompletionSource<TResult>
	{
		// Token: 0x06003B27 RID: 15143 RVA: 0x000D684E File Offset: 0x000D4A4E
		public TaskCompletionSource()
		{
			this.m_task = new Task<TResult>();
		}

		// Token: 0x06003B28 RID: 15144 RVA: 0x000D6861 File Offset: 0x000D4A61
		public TaskCompletionSource(TaskCreationOptions creationOptions)
			: this(null, creationOptions)
		{
		}

		// Token: 0x06003B29 RID: 15145 RVA: 0x000D686B File Offset: 0x000D4A6B
		public TaskCompletionSource(object state)
			: this(state, TaskCreationOptions.None)
		{
		}

		// Token: 0x06003B2A RID: 15146 RVA: 0x000D6875 File Offset: 0x000D4A75
		public TaskCompletionSource(object state, TaskCreationOptions creationOptions)
		{
			this.m_task = new Task<TResult>(state, creationOptions);
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06003B2B RID: 15147 RVA: 0x000D688A File Offset: 0x000D4A8A
		public Task<TResult> Task
		{
			get
			{
				return this.m_task;
			}
		}

		// Token: 0x06003B2C RID: 15148 RVA: 0x000D6894 File Offset: 0x000D4A94
		private void SpinUntilCompleted()
		{
			SpinWait spinWait = default(SpinWait);
			while (!this.m_task.IsCompleted)
			{
				spinWait.SpinOnce();
			}
		}

		// Token: 0x06003B2D RID: 15149 RVA: 0x000D68BF File Offset: 0x000D4ABF
		public bool TrySetException(Exception exception)
		{
			if (exception == null)
			{
				throw new ArgumentNullException("exception");
			}
			bool flag = this.m_task.TrySetException(exception);
			if (!flag && !this.m_task.IsCompleted)
			{
				this.SpinUntilCompleted();
			}
			return flag;
		}

		// Token: 0x06003B2E RID: 15150 RVA: 0x000D68F4 File Offset: 0x000D4AF4
		public bool TrySetException(IEnumerable<Exception> exceptions)
		{
			if (exceptions == null)
			{
				throw new ArgumentNullException("exceptions");
			}
			List<Exception> list = new List<Exception>();
			foreach (Exception ex in exceptions)
			{
				if (ex == null)
				{
					throw new ArgumentException(Environment.GetResourceString("The exceptions collection included at least one null element."), "exceptions");
				}
				list.Add(ex);
			}
			if (list.Count == 0)
			{
				throw new ArgumentException(Environment.GetResourceString("The exceptions collection was empty."), "exceptions");
			}
			bool flag = this.m_task.TrySetException(list);
			if (!flag && !this.m_task.IsCompleted)
			{
				this.SpinUntilCompleted();
			}
			return flag;
		}

		// Token: 0x06003B2F RID: 15151 RVA: 0x000D69A8 File Offset: 0x000D4BA8
		internal bool TrySetException(IEnumerable<ExceptionDispatchInfo> exceptions)
		{
			bool flag = this.m_task.TrySetException(exceptions);
			if (!flag && !this.m_task.IsCompleted)
			{
				this.SpinUntilCompleted();
			}
			return flag;
		}

		// Token: 0x06003B30 RID: 15152 RVA: 0x000D69CC File Offset: 0x000D4BCC
		public void SetException(Exception exception)
		{
			if (exception == null)
			{
				throw new ArgumentNullException("exception");
			}
			if (!this.TrySetException(exception))
			{
				throw new InvalidOperationException(Environment.GetResourceString("An attempt was made to transition a task to a final state when it had already completed."));
			}
		}

		// Token: 0x06003B31 RID: 15153 RVA: 0x000D69F5 File Offset: 0x000D4BF5
		public void SetException(IEnumerable<Exception> exceptions)
		{
			if (!this.TrySetException(exceptions))
			{
				throw new InvalidOperationException(Environment.GetResourceString("An attempt was made to transition a task to a final state when it had already completed."));
			}
		}

		// Token: 0x06003B32 RID: 15154 RVA: 0x000D6A10 File Offset: 0x000D4C10
		public bool TrySetResult(TResult result)
		{
			bool flag = this.m_task.TrySetResult(result);
			if (!flag && !this.m_task.IsCompleted)
			{
				this.SpinUntilCompleted();
			}
			return flag;
		}

		// Token: 0x06003B33 RID: 15155 RVA: 0x000D6A34 File Offset: 0x000D4C34
		public void SetResult(TResult result)
		{
			if (!this.TrySetResult(result))
			{
				throw new InvalidOperationException(Environment.GetResourceString("An attempt was made to transition a task to a final state when it had already completed."));
			}
		}

		// Token: 0x06003B34 RID: 15156 RVA: 0x000D6A50 File Offset: 0x000D4C50
		public bool TrySetCanceled()
		{
			return this.TrySetCanceled(default(CancellationToken));
		}

		// Token: 0x06003B35 RID: 15157 RVA: 0x000D6A6C File Offset: 0x000D4C6C
		public bool TrySetCanceled(CancellationToken cancellationToken)
		{
			bool flag = this.m_task.TrySetCanceled(cancellationToken);
			if (!flag && !this.m_task.IsCompleted)
			{
				this.SpinUntilCompleted();
			}
			return flag;
		}

		// Token: 0x06003B36 RID: 15158 RVA: 0x000D6A90 File Offset: 0x000D4C90
		public void SetCanceled()
		{
			if (!this.TrySetCanceled())
			{
				throw new InvalidOperationException(Environment.GetResourceString("An attempt was made to transition a task to a final state when it had already completed."));
			}
		}

		// Token: 0x04001EEA RID: 7914
		private readonly Task<TResult> m_task;
	}
}
