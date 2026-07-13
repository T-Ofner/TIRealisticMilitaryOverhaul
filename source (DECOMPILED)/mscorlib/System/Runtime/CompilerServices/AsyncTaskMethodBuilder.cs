using System;
using System.Diagnostics;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using System.Threading.Tasks;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200083D RID: 2109
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
	public struct AsyncTaskMethodBuilder
	{
		// Token: 0x060053C2 RID: 21442 RVA: 0x00126634 File Offset: 0x00124834
		public static AsyncTaskMethodBuilder Create()
		{
			return default(AsyncTaskMethodBuilder);
		}

		// Token: 0x060053C3 RID: 21443 RVA: 0x0012664C File Offset: 0x0012484C
		[DebuggerStepThrough]
		[SecuritySafeCritical]
		public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
		{
			if (stateMachine == null)
			{
				throw new ArgumentNullException("stateMachine");
			}
			ExecutionContextSwitcher executionContextSwitcher = default(ExecutionContextSwitcher);
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				ExecutionContext.EstablishCopyOnWriteScope(ref executionContextSwitcher);
				stateMachine.MoveNext();
			}
			finally
			{
				executionContextSwitcher.Undo();
			}
		}

		// Token: 0x060053C4 RID: 21444 RVA: 0x001266AC File Offset: 0x001248AC
		public void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			this.m_builder.SetStateMachine(stateMachine);
		}

		// Token: 0x060053C5 RID: 21445 RVA: 0x001266BA File Offset: 0x001248BA
		public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : INotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			this.m_builder.AwaitOnCompleted<TAwaiter, TStateMachine>(ref awaiter, ref stateMachine);
		}

		// Token: 0x060053C6 RID: 21446 RVA: 0x001266C9 File Offset: 0x001248C9
		public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			this.m_builder.AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref awaiter, ref stateMachine);
		}

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x060053C7 RID: 21447 RVA: 0x001266D8 File Offset: 0x001248D8
		public Task Task
		{
			get
			{
				return this.m_builder.Task;
			}
		}

		// Token: 0x060053C8 RID: 21448 RVA: 0x001266E5 File Offset: 0x001248E5
		public void SetResult()
		{
			this.m_builder.SetResult(AsyncTaskMethodBuilder.s_cachedCompleted);
		}

		// Token: 0x060053C9 RID: 21449 RVA: 0x001266F7 File Offset: 0x001248F7
		public void SetException(Exception exception)
		{
			this.m_builder.SetException(exception);
		}

		// Token: 0x060053CA RID: 21450 RVA: 0x00126705 File Offset: 0x00124905
		internal void SetNotificationForWaitCompletion(bool enabled)
		{
			this.m_builder.SetNotificationForWaitCompletion(enabled);
		}

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x060053CB RID: 21451 RVA: 0x00126713 File Offset: 0x00124913
		private object ObjectIdForDebugger
		{
			get
			{
				return this.Task;
			}
		}

		// Token: 0x04002B8A RID: 11146
		private static readonly Task<VoidTaskResult> s_cachedCompleted = AsyncTaskMethodBuilder<VoidTaskResult>.s_defaultResultTask;

		// Token: 0x04002B8B RID: 11147
		private AsyncTaskMethodBuilder<VoidTaskResult> m_builder;
	}
}
