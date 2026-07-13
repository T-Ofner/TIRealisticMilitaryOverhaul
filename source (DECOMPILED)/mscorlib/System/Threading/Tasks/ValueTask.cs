using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Threading.Tasks
{
	// Token: 0x020004B5 RID: 1205
	[AsyncMethodBuilder(typeof(AsyncValueTaskMethodBuilder<>))]
	[StructLayout(LayoutKind.Auto)]
	public struct ValueTask<TResult> : IEquatable<ValueTask<TResult>>
	{
		// Token: 0x0600386F RID: 14447 RVA: 0x000CC8A3 File Offset: 0x000CAAA3
		public ValueTask(TResult result)
		{
			this._task = null;
			this._result = result;
		}

		// Token: 0x06003870 RID: 14448 RVA: 0x000CC8B3 File Offset: 0x000CAAB3
		public ValueTask(Task<TResult> task)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			this._task = task;
			this._result = default(TResult);
		}

		// Token: 0x06003871 RID: 14449 RVA: 0x000CC8D8 File Offset: 0x000CAAD8
		public override int GetHashCode()
		{
			if (this._task != null)
			{
				return this._task.GetHashCode();
			}
			if (this._result == null)
			{
				return 0;
			}
			TResult result = this._result;
			return result.GetHashCode();
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x000CC91C File Offset: 0x000CAB1C
		public override bool Equals(object obj)
		{
			return obj is ValueTask<TResult> && this.Equals((ValueTask<TResult>)obj);
		}

		// Token: 0x06003873 RID: 14451 RVA: 0x000CC934 File Offset: 0x000CAB34
		public bool Equals(ValueTask<TResult> other)
		{
			if (this._task == null && other._task == null)
			{
				return EqualityComparer<TResult>.Default.Equals(this._result, other._result);
			}
			return this._task == other._task;
		}

		// Token: 0x06003874 RID: 14452 RVA: 0x000CC96B File Offset: 0x000CAB6B
		public static bool operator ==(ValueTask<TResult> left, ValueTask<TResult> right)
		{
			return left.Equals(right);
		}

		// Token: 0x06003875 RID: 14453 RVA: 0x000CC975 File Offset: 0x000CAB75
		public static bool operator !=(ValueTask<TResult> left, ValueTask<TResult> right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06003876 RID: 14454 RVA: 0x000CC982 File Offset: 0x000CAB82
		public Task<TResult> AsTask()
		{
			return this._task ?? Task.FromResult<TResult>(this._result);
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06003877 RID: 14455 RVA: 0x000CC999 File Offset: 0x000CAB99
		public bool IsCompleted
		{
			get
			{
				return this._task == null || this._task.IsCompleted;
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06003878 RID: 14456 RVA: 0x000CC9B0 File Offset: 0x000CABB0
		public bool IsCompletedSuccessfully
		{
			get
			{
				return this._task == null || this._task.Status == TaskStatus.RanToCompletion;
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06003879 RID: 14457 RVA: 0x000CC9CA File Offset: 0x000CABCA
		public bool IsFaulted
		{
			get
			{
				return this._task != null && this._task.IsFaulted;
			}
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x0600387A RID: 14458 RVA: 0x000CC9E1 File Offset: 0x000CABE1
		public bool IsCanceled
		{
			get
			{
				return this._task != null && this._task.IsCanceled;
			}
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x0600387B RID: 14459 RVA: 0x000CC9F8 File Offset: 0x000CABF8
		public TResult Result
		{
			get
			{
				if (this._task != null)
				{
					return this._task.GetAwaiter().GetResult();
				}
				return this._result;
			}
		}

		// Token: 0x0600387C RID: 14460 RVA: 0x000CCA27 File Offset: 0x000CAC27
		public ValueTaskAwaiter<TResult> GetAwaiter()
		{
			return new ValueTaskAwaiter<TResult>(this);
		}

		// Token: 0x0600387D RID: 14461 RVA: 0x000CCA34 File Offset: 0x000CAC34
		public ConfiguredValueTaskAwaitable<TResult> ConfigureAwait(bool continueOnCapturedContext)
		{
			return new ConfiguredValueTaskAwaitable<TResult>(this, continueOnCapturedContext);
		}

		// Token: 0x0600387E RID: 14462 RVA: 0x000CCA44 File Offset: 0x000CAC44
		public override string ToString()
		{
			if (this._task != null)
			{
				if (this._task.Status != TaskStatus.RanToCompletion || this._task.Result == null)
				{
					return string.Empty;
				}
				TResult tresult = this._task.Result;
				return tresult.ToString();
			}
			else
			{
				if (this._result == null)
				{
					return string.Empty;
				}
				TResult tresult = this._result;
				return tresult.ToString();
			}
		}

		// Token: 0x0600387F RID: 14463 RVA: 0x000CCAC0 File Offset: 0x000CACC0
		public static AsyncValueTaskMethodBuilder<TResult> CreateAsyncMethodBuilder()
		{
			return AsyncValueTaskMethodBuilder<TResult>.Create();
		}

		// Token: 0x04001D91 RID: 7569
		internal readonly Task<TResult> _task;

		// Token: 0x04001D92 RID: 7570
		internal readonly TResult _result;
	}
}
