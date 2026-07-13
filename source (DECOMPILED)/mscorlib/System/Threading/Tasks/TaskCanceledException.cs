using System;
using System.Runtime.Serialization;

namespace System.Threading.Tasks
{
	// Token: 0x0200050B RID: 1291
	[Serializable]
	public class TaskCanceledException : OperationCanceledException
	{
		// Token: 0x06003B21 RID: 15137 RVA: 0x000D67DD File Offset: 0x000D49DD
		public TaskCanceledException()
			: base(Environment.GetResourceString("A task was canceled."))
		{
		}

		// Token: 0x06003B22 RID: 15138 RVA: 0x000D67EF File Offset: 0x000D49EF
		public TaskCanceledException(string message)
			: base(message)
		{
		}

		// Token: 0x06003B23 RID: 15139 RVA: 0x000D67F8 File Offset: 0x000D49F8
		public TaskCanceledException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06003B24 RID: 15140 RVA: 0x000D6804 File Offset: 0x000D4A04
		public TaskCanceledException(Task task)
			: base(Environment.GetResourceString("A task was canceled."), (task != null) ? task.CancellationToken : default(CancellationToken))
		{
			this.m_canceledTask = task;
		}

		// Token: 0x06003B25 RID: 15141 RVA: 0x000D683C File Offset: 0x000D4A3C
		protected TaskCanceledException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06003B26 RID: 15142 RVA: 0x000D6846 File Offset: 0x000D4A46
		public Task Task
		{
			get
			{
				return this.m_canceledTask;
			}
		}

		// Token: 0x04001EE9 RID: 7913
		[NonSerialized]
		private Task m_canceledTask;
	}
}
