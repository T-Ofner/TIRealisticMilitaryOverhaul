using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading.Tasks;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000832 RID: 2098
	[StructLayout(LayoutKind.Auto)]
	public struct AsyncValueTaskMethodBuilder<TResult>
	{
		// Token: 0x06005393 RID: 21395 RVA: 0x00125D00 File Offset: 0x00123F00
		public static AsyncValueTaskMethodBuilder<TResult> Create()
		{
			return new AsyncValueTaskMethodBuilder<TResult>
			{
				_methodBuilder = AsyncTaskMethodBuilder<TResult>.Create()
			};
		}

		// Token: 0x06005394 RID: 21396 RVA: 0x00125D22 File Offset: 0x00123F22
		public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
		{
			this._methodBuilder.Start<TStateMachine>(ref stateMachine);
		}

		// Token: 0x06005395 RID: 21397 RVA: 0x00125D30 File Offset: 0x00123F30
		public void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			this._methodBuilder.SetStateMachine(stateMachine);
		}

		// Token: 0x06005396 RID: 21398 RVA: 0x00125D3E File Offset: 0x00123F3E
		public void SetResult(TResult result)
		{
			if (this._useBuilder)
			{
				this._methodBuilder.SetResult(result);
				return;
			}
			this._result = result;
			this._haveResult = true;
		}

		// Token: 0x06005397 RID: 21399 RVA: 0x00125D63 File Offset: 0x00123F63
		public void SetException(Exception exception)
		{
			this._methodBuilder.SetException(exception);
		}

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06005398 RID: 21400 RVA: 0x00125D71 File Offset: 0x00123F71
		public ValueTask<TResult> Task
		{
			get
			{
				if (this._haveResult)
				{
					return new ValueTask<TResult>(this._result);
				}
				this._useBuilder = true;
				return new ValueTask<TResult>(this._methodBuilder.Task);
			}
		}

		// Token: 0x06005399 RID: 21401 RVA: 0x00125D9E File Offset: 0x00123F9E
		public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : INotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			this._useBuilder = true;
			this._methodBuilder.AwaitOnCompleted<TAwaiter, TStateMachine>(ref awaiter, ref stateMachine);
		}

		// Token: 0x0600539A RID: 21402 RVA: 0x00125DB4 File Offset: 0x00123FB4
		[SecuritySafeCritical]
		public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			this._useBuilder = true;
			this._methodBuilder.AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref awaiter, ref stateMachine);
		}

		// Token: 0x04002B79 RID: 11129
		private AsyncTaskMethodBuilder<TResult> _methodBuilder;

		// Token: 0x04002B7A RID: 11130
		private TResult _result;

		// Token: 0x04002B7B RID: 11131
		private bool _haveResult;

		// Token: 0x04002B7C RID: 11132
		private bool _useBuilder;
	}
}
