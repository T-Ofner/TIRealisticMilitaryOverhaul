using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000529 RID: 1321
	internal sealed class DecoupledTask : IDecoupledTask
	{
		// Token: 0x06003C22 RID: 15394 RVA: 0x000D91BF File Offset: 0x000D73BF
		public DecoupledTask(Task task)
		{
			this.Task = task;
		}

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x06003C23 RID: 15395 RVA: 0x000D91CE File Offset: 0x000D73CE
		public bool IsCompleted
		{
			get
			{
				return this.Task.IsCompleted;
			}
		}

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06003C24 RID: 15396 RVA: 0x000D91DB File Offset: 0x000D73DB
		// (set) Token: 0x06003C25 RID: 15397 RVA: 0x000D91E3 File Offset: 0x000D73E3
		public Task Task { get; private set; }
	}
}
