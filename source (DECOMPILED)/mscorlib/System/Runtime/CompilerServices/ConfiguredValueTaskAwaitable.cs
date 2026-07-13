using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000833 RID: 2099
	[StructLayout(LayoutKind.Auto)]
	public struct ConfiguredValueTaskAwaitable<TResult>
	{
		// Token: 0x0600539B RID: 21403 RVA: 0x00125DCA File Offset: 0x00123FCA
		internal ConfiguredValueTaskAwaitable(ValueTask<TResult> value, bool continueOnCapturedContext)
		{
			this._value = value;
			this._continueOnCapturedContext = continueOnCapturedContext;
		}

		// Token: 0x0600539C RID: 21404 RVA: 0x00125DDA File Offset: 0x00123FDA
		public ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter GetAwaiter()
		{
			return new ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter(this._value, this._continueOnCapturedContext);
		}

		// Token: 0x04002B7D RID: 11133
		private readonly ValueTask<TResult> _value;

		// Token: 0x04002B7E RID: 11134
		private readonly bool _continueOnCapturedContext;

		// Token: 0x02000834 RID: 2100
		[StructLayout(LayoutKind.Auto)]
		public struct ConfiguredValueTaskAwaiter : ICriticalNotifyCompletion, INotifyCompletion
		{
			// Token: 0x0600539D RID: 21405 RVA: 0x00125DED File Offset: 0x00123FED
			internal ConfiguredValueTaskAwaiter(ValueTask<TResult> value, bool continueOnCapturedContext)
			{
				this._value = value;
				this._continueOnCapturedContext = continueOnCapturedContext;
			}

			// Token: 0x17000E9F RID: 3743
			// (get) Token: 0x0600539E RID: 21406 RVA: 0x00125E00 File Offset: 0x00124000
			public bool IsCompleted
			{
				get
				{
					return this._value.IsCompleted;
				}
			}

			// Token: 0x0600539F RID: 21407 RVA: 0x00125E1C File Offset: 0x0012401C
			public TResult GetResult()
			{
				if (this._value._task != null)
				{
					return this._value._task.GetAwaiter().GetResult();
				}
				return this._value._result;
			}

			// Token: 0x060053A0 RID: 21408 RVA: 0x00125E5C File Offset: 0x0012405C
			public void OnCompleted(Action continuation)
			{
				this._value.AsTask().ConfigureAwait(this._continueOnCapturedContext).GetAwaiter()
					.OnCompleted(continuation);
			}

			// Token: 0x060053A1 RID: 21409 RVA: 0x00125E94 File Offset: 0x00124094
			public void UnsafeOnCompleted(Action continuation)
			{
				this._value.AsTask().ConfigureAwait(this._continueOnCapturedContext).GetAwaiter()
					.UnsafeOnCompleted(continuation);
			}

			// Token: 0x04002B7F RID: 11135
			private readonly ValueTask<TResult> _value;

			// Token: 0x04002B80 RID: 11136
			private readonly bool _continueOnCapturedContext;
		}
	}
}
