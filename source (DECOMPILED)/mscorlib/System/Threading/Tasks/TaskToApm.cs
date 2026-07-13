using System;
using System.IO;

namespace System.Threading.Tasks
{
	// Token: 0x02000523 RID: 1315
	internal static class TaskToApm
	{
		// Token: 0x06003C03 RID: 15363 RVA: 0x000D8DF8 File Offset: 0x000D6FF8
		public static IAsyncResult Begin(Task task, AsyncCallback callback, object state)
		{
			IAsyncResult asyncResult;
			if (task.IsCompleted)
			{
				asyncResult = new TaskToApm.TaskWrapperAsyncResult(task, state, true);
				if (callback != null)
				{
					callback(asyncResult);
				}
			}
			else
			{
				IAsyncResult asyncResult3;
				if (task.AsyncState != state)
				{
					IAsyncResult asyncResult2 = new TaskToApm.TaskWrapperAsyncResult(task, state, false);
					asyncResult3 = asyncResult2;
				}
				else
				{
					asyncResult3 = task;
				}
				asyncResult = asyncResult3;
				if (callback != null)
				{
					TaskToApm.InvokeCallbackWhenTaskCompletes(task, callback, asyncResult);
				}
			}
			return asyncResult;
		}

		// Token: 0x06003C04 RID: 15364 RVA: 0x000D8E48 File Offset: 0x000D7048
		public static void End(IAsyncResult asyncResult)
		{
			TaskToApm.TaskWrapperAsyncResult taskWrapperAsyncResult = asyncResult as TaskToApm.TaskWrapperAsyncResult;
			Task task;
			if (taskWrapperAsyncResult != null)
			{
				task = taskWrapperAsyncResult.Task;
			}
			else
			{
				task = asyncResult as Task;
			}
			if (task == null)
			{
				__Error.WrongAsyncResult();
			}
			task.GetAwaiter().GetResult();
		}

		// Token: 0x06003C05 RID: 15365 RVA: 0x000D8E88 File Offset: 0x000D7088
		public static TResult End<TResult>(IAsyncResult asyncResult)
		{
			TaskToApm.TaskWrapperAsyncResult taskWrapperAsyncResult = asyncResult as TaskToApm.TaskWrapperAsyncResult;
			Task<TResult> task;
			if (taskWrapperAsyncResult != null)
			{
				task = taskWrapperAsyncResult.Task as Task<TResult>;
			}
			else
			{
				task = asyncResult as Task<TResult>;
			}
			if (task == null)
			{
				__Error.WrongAsyncResult();
			}
			return task.GetAwaiter().GetResult();
		}

		// Token: 0x06003C06 RID: 15366 RVA: 0x000D8ECC File Offset: 0x000D70CC
		private static void InvokeCallbackWhenTaskCompletes(Task antecedent, AsyncCallback callback, IAsyncResult asyncResult)
		{
			antecedent.ConfigureAwait(false).GetAwaiter().OnCompleted(delegate
			{
				callback(asyncResult);
			});
		}

		// Token: 0x02000524 RID: 1316
		private sealed class TaskWrapperAsyncResult : IAsyncResult
		{
			// Token: 0x06003C07 RID: 15367 RVA: 0x000D8F10 File Offset: 0x000D7110
			internal TaskWrapperAsyncResult(Task task, object state, bool completedSynchronously)
			{
				this.Task = task;
				this.m_state = state;
				this.m_completedSynchronously = completedSynchronously;
			}

			// Token: 0x170009D0 RID: 2512
			// (get) Token: 0x06003C08 RID: 15368 RVA: 0x000D8F2D File Offset: 0x000D712D
			object IAsyncResult.AsyncState
			{
				get
				{
					return this.m_state;
				}
			}

			// Token: 0x170009D1 RID: 2513
			// (get) Token: 0x06003C09 RID: 15369 RVA: 0x000D8F35 File Offset: 0x000D7135
			bool IAsyncResult.CompletedSynchronously
			{
				get
				{
					return this.m_completedSynchronously;
				}
			}

			// Token: 0x170009D2 RID: 2514
			// (get) Token: 0x06003C0A RID: 15370 RVA: 0x000D8F3D File Offset: 0x000D713D
			bool IAsyncResult.IsCompleted
			{
				get
				{
					return this.Task.IsCompleted;
				}
			}

			// Token: 0x170009D3 RID: 2515
			// (get) Token: 0x06003C0B RID: 15371 RVA: 0x000D8F4A File Offset: 0x000D714A
			WaitHandle IAsyncResult.AsyncWaitHandle
			{
				get
				{
					return ((IAsyncResult)this.Task).AsyncWaitHandle;
				}
			}

			// Token: 0x04001F1A RID: 7962
			internal readonly Task Task;

			// Token: 0x04001F1B RID: 7963
			private readonly object m_state;

			// Token: 0x04001F1C RID: 7964
			private readonly bool m_completedSynchronously;
		}
	}
}
