using System;
using System.Security;
using System.Security.Permissions;
using System.Threading.Tasks;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000855 RID: 2133
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
	public struct TaskAwaiter<TResult> : ICriticalNotifyCompletion, INotifyCompletion
	{
		// Token: 0x0600541A RID: 21530 RVA: 0x00127378 File Offset: 0x00125578
		internal TaskAwaiter(Task<TResult> task)
		{
			this.m_task = task;
		}

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x0600541B RID: 21531 RVA: 0x00127381 File Offset: 0x00125581
		public bool IsCompleted
		{
			get
			{
				return this.m_task.IsCompleted;
			}
		}

		// Token: 0x0600541C RID: 21532 RVA: 0x0012738E File Offset: 0x0012558E
		[SecuritySafeCritical]
		public void OnCompleted(Action continuation)
		{
			TaskAwaiter.OnCompletedInternal(this.m_task, continuation, true, true);
		}

		// Token: 0x0600541D RID: 21533 RVA: 0x0012739E File Offset: 0x0012559E
		[SecurityCritical]
		public void UnsafeOnCompleted(Action continuation)
		{
			TaskAwaiter.OnCompletedInternal(this.m_task, continuation, true, false);
		}

		// Token: 0x0600541E RID: 21534 RVA: 0x001273AE File Offset: 0x001255AE
		public TResult GetResult()
		{
			TaskAwaiter.ValidateEnd(this.m_task);
			return this.m_task.ResultOnSuccess;
		}

		// Token: 0x04002BAA RID: 11178
		private readonly Task<TResult> m_task;
	}
}
