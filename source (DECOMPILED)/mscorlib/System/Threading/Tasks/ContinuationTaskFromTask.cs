using System;

namespace System.Threading.Tasks
{
	// Token: 0x0200050D RID: 1293
	internal sealed class ContinuationTaskFromTask : Task
	{
		// Token: 0x06003B37 RID: 15159 RVA: 0x000D6AAC File Offset: 0x000D4CAC
		public ContinuationTaskFromTask(Task antecedent, Delegate action, object state, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, ref StackCrawlMark stackMark)
			: base(action, state, Task.InternalCurrentIfAttached(creationOptions), default(CancellationToken), creationOptions, internalOptions, null)
		{
			this.m_antecedent = antecedent;
			base.PossiblyCaptureContext(ref stackMark);
		}

		// Token: 0x06003B38 RID: 15160 RVA: 0x000D6AE8 File Offset: 0x000D4CE8
		internal override void InnerInvoke()
		{
			Task antecedent = this.m_antecedent;
			this.m_antecedent = null;
			antecedent.NotifyDebuggerOfWaitCompletionIfNecessary();
			Action<Task> action = this.m_action as Action<Task>;
			if (action != null)
			{
				action(antecedent);
				return;
			}
			Action<Task, object> action2 = this.m_action as Action<Task, object>;
			if (action2 != null)
			{
				action2(antecedent, this.m_stateObject);
				return;
			}
		}

		// Token: 0x04001EEB RID: 7915
		private Task m_antecedent;
	}
}
