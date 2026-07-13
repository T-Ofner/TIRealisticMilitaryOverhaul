using System;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x0200018D RID: 397
	[Serializable]
	public sealed class InsufficientExecutionStackException : SystemException
	{
		// Token: 0x060010AC RID: 4268 RVA: 0x000473A9 File Offset: 0x000455A9
		public InsufficientExecutionStackException()
			: base(Environment.GetResourceString("Insufficient stack to continue executing the program safely. This can happen from having too many functions on the call stack or function on the stack using too much stack space."))
		{
			base.SetErrorCode(-2146232968);
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x000473C6 File Offset: 0x000455C6
		public InsufficientExecutionStackException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146232968);
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x000473DA File Offset: 0x000455DA
		public InsufficientExecutionStackException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146232968);
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x00031FC1 File Offset: 0x000301C1
		private InsufficientExecutionStackException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
