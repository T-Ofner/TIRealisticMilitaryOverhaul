using System;
using System.Security;
using System.Security.Permissions;
using System.Threading.Tasks;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000856 RID: 2134
	public struct ConfiguredTaskAwaitable
	{
		// Token: 0x0600541F RID: 21535 RVA: 0x001273C6 File Offset: 0x001255C6
		internal ConfiguredTaskAwaitable(Task task, bool continueOnCapturedContext)
		{
			this.m_configuredTaskAwaiter = new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(task, continueOnCapturedContext);
		}

		// Token: 0x06005420 RID: 21536 RVA: 0x001273D5 File Offset: 0x001255D5
		public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter GetAwaiter()
		{
			return this.m_configuredTaskAwaiter;
		}

		// Token: 0x04002BAB RID: 11179
		private readonly ConfiguredTaskAwaitable.ConfiguredTaskAwaiter m_configuredTaskAwaiter;

		// Token: 0x02000857 RID: 2135
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
		public struct ConfiguredTaskAwaiter : ICriticalNotifyCompletion, INotifyCompletion
		{
			// Token: 0x06005421 RID: 21537 RVA: 0x001273DD File Offset: 0x001255DD
			internal ConfiguredTaskAwaiter(Task task, bool continueOnCapturedContext)
			{
				this.m_task = task;
				this.m_continueOnCapturedContext = continueOnCapturedContext;
			}

			// Token: 0x17000EB2 RID: 3762
			// (get) Token: 0x06005422 RID: 21538 RVA: 0x001273ED File Offset: 0x001255ED
			public bool IsCompleted
			{
				get
				{
					return this.m_task.IsCompleted;
				}
			}

			// Token: 0x06005423 RID: 21539 RVA: 0x001273FA File Offset: 0x001255FA
			[SecuritySafeCritical]
			public void OnCompleted(Action continuation)
			{
				TaskAwaiter.OnCompletedInternal(this.m_task, continuation, this.m_continueOnCapturedContext, true);
			}

			// Token: 0x06005424 RID: 21540 RVA: 0x0012740F File Offset: 0x0012560F
			[SecurityCritical]
			public void UnsafeOnCompleted(Action continuation)
			{
				TaskAwaiter.OnCompletedInternal(this.m_task, continuation, this.m_continueOnCapturedContext, false);
			}

			// Token: 0x06005425 RID: 21541 RVA: 0x00127424 File Offset: 0x00125624
			public void GetResult()
			{
				TaskAwaiter.ValidateEnd(this.m_task);
			}

			// Token: 0x04002BAC RID: 11180
			private readonly Task m_task;

			// Token: 0x04002BAD RID: 11181
			private readonly bool m_continueOnCapturedContext;
		}
	}
}
