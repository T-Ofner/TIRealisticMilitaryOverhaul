using System;

namespace System.Threading.Tasks
{
	// Token: 0x0200052A RID: 1322
	internal sealed class DecoupledTask<T> : IDecoupledTask
	{
		// Token: 0x06003C26 RID: 15398 RVA: 0x000D91EC File Offset: 0x000D73EC
		public DecoupledTask(Task<T> task)
		{
			this.Task = task;
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06003C27 RID: 15399 RVA: 0x000D91FB File Offset: 0x000D73FB
		public bool IsCompleted
		{
			get
			{
				return this.Task.IsCompleted;
			}
		}

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06003C28 RID: 15400 RVA: 0x000D9208 File Offset: 0x000D7408
		// (set) Token: 0x06003C29 RID: 15401 RVA: 0x000D9210 File Offset: 0x000D7410
		public Task<T> Task { get; private set; }
	}
}
