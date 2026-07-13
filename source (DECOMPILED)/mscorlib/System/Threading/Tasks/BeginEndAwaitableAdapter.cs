using System;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Threading.Tasks
{
	// Token: 0x020004BB RID: 1211
	internal sealed class BeginEndAwaitableAdapter : ICriticalNotifyCompletion, INotifyCompletion
	{
		// Token: 0x06003888 RID: 14472 RVA: 0x00002119 File Offset: 0x00000319
		public BeginEndAwaitableAdapter GetAwaiter()
		{
			return this;
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06003889 RID: 14473 RVA: 0x000CCADA File Offset: 0x000CACDA
		public bool IsCompleted
		{
			get
			{
				return this._continuation == BeginEndAwaitableAdapter.CALLBACK_RAN;
			}
		}

		// Token: 0x0600388A RID: 14474 RVA: 0x000CCAEC File Offset: 0x000CACEC
		[SecurityCritical]
		public void UnsafeOnCompleted(Action continuation)
		{
			this.OnCompleted(continuation);
		}

		// Token: 0x0600388B RID: 14475 RVA: 0x000CCAF5 File Offset: 0x000CACF5
		public void OnCompleted(Action continuation)
		{
			if (this._continuation == BeginEndAwaitableAdapter.CALLBACK_RAN || Interlocked.CompareExchange<Action>(ref this._continuation, continuation, null) == BeginEndAwaitableAdapter.CALLBACK_RAN)
			{
				Task.Run(continuation);
			}
		}

		// Token: 0x0600388C RID: 14476 RVA: 0x000CCB29 File Offset: 0x000CAD29
		public IAsyncResult GetResult()
		{
			IAsyncResult asyncResult = this._asyncResult;
			this._asyncResult = null;
			this._continuation = null;
			return asyncResult;
		}

		// Token: 0x04001DA6 RID: 7590
		private static readonly Action CALLBACK_RAN = delegate
		{
		};

		// Token: 0x04001DA7 RID: 7591
		private IAsyncResult _asyncResult;

		// Token: 0x04001DA8 RID: 7592
		private Action _continuation;

		// Token: 0x04001DA9 RID: 7593
		public static readonly AsyncCallback Callback = delegate(IAsyncResult asyncResult)
		{
			BeginEndAwaitableAdapter beginEndAwaitableAdapter = (BeginEndAwaitableAdapter)asyncResult.AsyncState;
			beginEndAwaitableAdapter._asyncResult = asyncResult;
			Action action = Interlocked.Exchange<Action>(ref beginEndAwaitableAdapter._continuation, BeginEndAwaitableAdapter.CALLBACK_RAN);
			if (action != null)
			{
				action();
			}
		};
	}
}
