using System;
using System.Threading.Tasks;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000835 RID: 2101
	public struct ValueTaskAwaiter<TResult> : ICriticalNotifyCompletion, INotifyCompletion
	{
		// Token: 0x060053A2 RID: 21410 RVA: 0x00125ECB File Offset: 0x001240CB
		internal ValueTaskAwaiter(ValueTask<TResult> value)
		{
			this._value = value;
		}

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x060053A3 RID: 21411 RVA: 0x00125ED4 File Offset: 0x001240D4
		public bool IsCompleted
		{
			get
			{
				return this._value.IsCompleted;
			}
		}

		// Token: 0x060053A4 RID: 21412 RVA: 0x00125EF0 File Offset: 0x001240F0
		public TResult GetResult()
		{
			if (this._value._task != null)
			{
				return this._value._task.GetAwaiter().GetResult();
			}
			return this._value._result;
		}

		// Token: 0x060053A5 RID: 21413 RVA: 0x00125F30 File Offset: 0x00124130
		public void OnCompleted(Action continuation)
		{
			this._value.AsTask().ConfigureAwait(true).GetAwaiter()
				.OnCompleted(continuation);
		}

		// Token: 0x060053A6 RID: 21414 RVA: 0x00125F64 File Offset: 0x00124164
		public void UnsafeOnCompleted(Action continuation)
		{
			this._value.AsTask().ConfigureAwait(true).GetAwaiter()
				.UnsafeOnCompleted(continuation);
		}

		// Token: 0x04002B81 RID: 11137
		private readonly ValueTask<TResult> _value;
	}
}
