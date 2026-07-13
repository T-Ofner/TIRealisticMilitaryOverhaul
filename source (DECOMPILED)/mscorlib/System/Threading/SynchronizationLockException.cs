using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Threading
{
	// Token: 0x02000481 RID: 1153
	[ComVisible(true)]
	[Serializable]
	public class SynchronizationLockException : SystemException
	{
		// Token: 0x0600365B RID: 13915 RVA: 0x000C831E File Offset: 0x000C651E
		public SynchronizationLockException()
			: base(Environment.GetResourceString("Object synchronization method was called from an unsynchronized block of code."))
		{
			base.SetErrorCode(-2146233064);
		}

		// Token: 0x0600365C RID: 13916 RVA: 0x000C833B File Offset: 0x000C653B
		public SynchronizationLockException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233064);
		}

		// Token: 0x0600365D RID: 13917 RVA: 0x000C834F File Offset: 0x000C654F
		public SynchronizationLockException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233064);
		}

		// Token: 0x0600365E RID: 13918 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected SynchronizationLockException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
