using System;
using System.Runtime.Serialization;

namespace System.Threading.Tasks
{
	// Token: 0x02000522 RID: 1314
	[Serializable]
	public class TaskSchedulerException : Exception
	{
		// Token: 0x06003BFE RID: 15358 RVA: 0x000D8DD0 File Offset: 0x000D6FD0
		public TaskSchedulerException()
			: base(Environment.GetResourceString("An exception was thrown by a TaskScheduler."))
		{
		}

		// Token: 0x06003BFF RID: 15359 RVA: 0x00047B84 File Offset: 0x00045D84
		public TaskSchedulerException(string message)
			: base(message)
		{
		}

		// Token: 0x06003C00 RID: 15360 RVA: 0x000D8DE2 File Offset: 0x000D6FE2
		public TaskSchedulerException(Exception innerException)
			: base(Environment.GetResourceString("An exception was thrown by a TaskScheduler."), innerException)
		{
		}

		// Token: 0x06003C01 RID: 15361 RVA: 0x00047B8D File Offset: 0x00045D8D
		public TaskSchedulerException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06003C02 RID: 15362 RVA: 0x000325DC File Offset: 0x000307DC
		protected TaskSchedulerException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
