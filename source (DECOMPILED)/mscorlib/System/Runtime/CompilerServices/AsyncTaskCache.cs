using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200083F RID: 2111
	internal static class AsyncTaskCache
	{
		// Token: 0x060053DA RID: 21466 RVA: 0x00126CA0 File Offset: 0x00124EA0
		private static Task<int>[] CreateInt32Tasks()
		{
			Task<int>[] array = new Task<int>[10];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = AsyncTaskCache.CreateCacheableTask<int>(i + -1);
			}
			return array;
		}

		// Token: 0x060053DB RID: 21467 RVA: 0x00126CD0 File Offset: 0x00124ED0
		internal static Task<TResult> CreateCacheableTask<TResult>(TResult result)
		{
			return new Task<TResult>(false, result, (TaskCreationOptions)16384, default(CancellationToken));
		}

		// Token: 0x04002B8F RID: 11151
		internal static readonly Task<bool> TrueTask = AsyncTaskCache.CreateCacheableTask<bool>(true);

		// Token: 0x04002B90 RID: 11152
		internal static readonly Task<bool> FalseTask = AsyncTaskCache.CreateCacheableTask<bool>(false);

		// Token: 0x04002B91 RID: 11153
		internal static readonly Task<int>[] Int32Tasks = AsyncTaskCache.CreateInt32Tasks();

		// Token: 0x04002B92 RID: 11154
		internal const int INCLUSIVE_INT32_MIN = -1;

		// Token: 0x04002B93 RID: 11155
		internal const int EXCLUSIVE_INT32_MAX = 9;
	}
}
