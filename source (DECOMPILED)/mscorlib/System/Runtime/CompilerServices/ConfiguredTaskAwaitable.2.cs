using System;
using System.Security;
using System.Security.Permissions;
using System.Threading.Tasks;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000858 RID: 2136
	public struct ConfiguredTaskAwaitable<TResult>
	{
		// Token: 0x06005426 RID: 21542 RVA: 0x00127431 File Offset: 0x00125631
		internal ConfiguredTaskAwaitable(Task<TResult> task, bool continueOnCapturedContext)
		{
			this.m_configuredTaskAwaiter = new ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter(task, continueOnCapturedContext);
		}

		// Token: 0x06005427 RID: 21543 RVA: 0x00127440 File Offset: 0x00125640
		public ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter GetAwaiter()
		{
			return this.m_configuredTaskAwaiter;
		}

		// Token: 0x04002BAE RID: 11182
		private readonly ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter m_configuredTaskAwaiter;

		// Token: 0x02000859 RID: 2137
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
		public struct ConfiguredTaskAwaiter : ICriticalNotifyCompletion, INotifyCompletion
		{
			// Token: 0x06005428 RID: 21544 RVA: 0x00127448 File Offset: 0x00125648
			internal ConfiguredTaskAwaiter(Task<TResult> task, bool continueOnCapturedContext)
			{
				this.m_task = task;
				this.m_continueOnCapturedContext = continueOnCapturedContext;
			}

			// Token: 0x17000EB3 RID: 3763
			// (get) Token: 0x06005429 RID: 21545 RVA: 0x00127458 File Offset: 0x00125658
			public bool IsCompleted
			{
				get
				{
					return this.m_task.IsCompleted;
				}
			}

			// Token: 0x0600542A RID: 21546 RVA: 0x00127465 File Offset: 0x00125665
			[SecuritySafeCritical]
			public void OnCompleted(Action continuation)
			{
				TaskAwaiter.OnCompletedInternal(this.m_task, continuation, this.m_continueOnCapturedContext, true);
			}

			// Token: 0x0600542B RID: 21547 RVA: 0x0012747A File Offset: 0x0012567A
			[SecurityCritical]
			public void UnsafeOnCompleted(Action continuation)
			{
				TaskAwaiter.OnCompletedInternal(this.m_task, continuation, this.m_continueOnCapturedContext, false);
			}

			// Token: 0x0600542C RID: 21548 RVA: 0x0012748F File Offset: 0x0012568F
			public TResult GetResult()
			{
				TaskAwaiter.ValidateEnd(this.m_task);
				return this.m_task.ResultOnSuccess;
			}

			// Token: 0x04002BAF RID: 11183
			private readonly Task<TResult> m_task;

			// Token: 0x04002BB0 RID: 11184
			private readonly bool m_continueOnCapturedContext;
		}
	}
}
