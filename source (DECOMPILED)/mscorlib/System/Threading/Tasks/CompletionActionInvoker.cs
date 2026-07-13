using System;
using System.Security;

namespace System.Threading.Tasks
{
	// Token: 0x020004FF RID: 1279
	internal sealed class CompletionActionInvoker : IThreadPoolWorkItem
	{
		// Token: 0x06003AFE RID: 15102 RVA: 0x000D633A File Offset: 0x000D453A
		internal CompletionActionInvoker(ITaskCompletionAction action, Task completingTask)
		{
			this.m_action = action;
			this.m_completingTask = completingTask;
		}

		// Token: 0x06003AFF RID: 15103 RVA: 0x000D6350 File Offset: 0x000D4550
		[SecurityCritical]
		public void ExecuteWorkItem()
		{
			this.m_action.Invoke(this.m_completingTask);
		}

		// Token: 0x06003B00 RID: 15104 RVA: 0x00002194 File Offset: 0x00000394
		[SecurityCritical]
		public void MarkAborted(ThreadAbortException tae)
		{
		}

		// Token: 0x04001EB7 RID: 7863
		private readonly ITaskCompletionAction m_action;

		// Token: 0x04001EB8 RID: 7864
		private readonly Task m_completingTask;
	}
}
