using System;
using System.Security;

namespace System.Threading
{
	// Token: 0x02000452 RID: 1106
	internal class CancellationCallbackInfo
	{
		// Token: 0x06003505 RID: 13573 RVA: 0x000C4340 File Offset: 0x000C2540
		internal CancellationCallbackInfo(Action<object> callback, object stateForCallback, SynchronizationContext targetSyncContext, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource)
		{
			this.Callback = callback;
			this.StateForCallback = stateForCallback;
			this.TargetSyncContext = targetSyncContext;
			this.TargetExecutionContext = targetExecutionContext;
			this.CancellationTokenSource = cancellationTokenSource;
		}

		// Token: 0x06003506 RID: 13574 RVA: 0x000C4370 File Offset: 0x000C2570
		[SecuritySafeCritical]
		internal void ExecuteCallback()
		{
			if (this.TargetExecutionContext != null)
			{
				ContextCallback contextCallback = CancellationCallbackInfo.s_executionContextCallback;
				if (contextCallback == null)
				{
					contextCallback = (CancellationCallbackInfo.s_executionContextCallback = new ContextCallback(CancellationCallbackInfo.ExecutionContextCallback));
				}
				ExecutionContext.Run(this.TargetExecutionContext, contextCallback, this);
				return;
			}
			CancellationCallbackInfo.ExecutionContextCallback(this);
		}

		// Token: 0x06003507 RID: 13575 RVA: 0x000C43B8 File Offset: 0x000C25B8
		[SecurityCritical]
		private static void ExecutionContextCallback(object obj)
		{
			CancellationCallbackInfo cancellationCallbackInfo = obj as CancellationCallbackInfo;
			cancellationCallbackInfo.Callback(cancellationCallbackInfo.StateForCallback);
		}

		// Token: 0x04001C42 RID: 7234
		internal readonly Action<object> Callback;

		// Token: 0x04001C43 RID: 7235
		internal readonly object StateForCallback;

		// Token: 0x04001C44 RID: 7236
		internal readonly SynchronizationContext TargetSyncContext;

		// Token: 0x04001C45 RID: 7237
		internal readonly ExecutionContext TargetExecutionContext;

		// Token: 0x04001C46 RID: 7238
		internal readonly CancellationTokenSource CancellationTokenSource;

		// Token: 0x04001C47 RID: 7239
		[SecurityCritical]
		private static ContextCallback s_executionContextCallback;
	}
}
