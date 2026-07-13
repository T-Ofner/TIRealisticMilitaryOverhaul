using System;

namespace System.Threading.Tasks
{
	// Token: 0x02000502 RID: 1282
	internal class ParallelForReplicaTask : Task
	{
		// Token: 0x06003B0B RID: 15115 RVA: 0x000D6464 File Offset: 0x000D4664
		internal ParallelForReplicaTask(Action<object> taskReplicaDelegate, object stateObject, Task parentTask, TaskScheduler taskScheduler, TaskCreationOptions creationOptionsForReplica, InternalTaskOptions internalOptionsForReplica)
			: base(taskReplicaDelegate, stateObject, parentTask, default(CancellationToken), creationOptionsForReplica, internalOptionsForReplica, taskScheduler)
		{
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x06003B0C RID: 15116 RVA: 0x000D6489 File Offset: 0x000D4689
		// (set) Token: 0x06003B0D RID: 15117 RVA: 0x000D6491 File Offset: 0x000D4691
		internal override object SavedStateForNextReplica
		{
			get
			{
				return this.m_stateForNextReplica;
			}
			set
			{
				this.m_stateForNextReplica = value;
			}
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06003B0E RID: 15118 RVA: 0x000D649A File Offset: 0x000D469A
		// (set) Token: 0x06003B0F RID: 15119 RVA: 0x000D64A2 File Offset: 0x000D46A2
		internal override object SavedStateFromPreviousReplica
		{
			get
			{
				return this.m_stateFromPreviousReplica;
			}
			set
			{
				this.m_stateFromPreviousReplica = value;
			}
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06003B10 RID: 15120 RVA: 0x000D64AB File Offset: 0x000D46AB
		// (set) Token: 0x06003B11 RID: 15121 RVA: 0x000D64B3 File Offset: 0x000D46B3
		internal override Task HandedOverChildReplica
		{
			get
			{
				return this.m_handedOverChildReplica;
			}
			set
			{
				this.m_handedOverChildReplica = value;
			}
		}

		// Token: 0x04001EBB RID: 7867
		internal object m_stateForNextReplica;

		// Token: 0x04001EBC RID: 7868
		internal object m_stateFromPreviousReplica;

		// Token: 0x04001EBD RID: 7869
		internal Task m_handedOverChildReplica;
	}
}
