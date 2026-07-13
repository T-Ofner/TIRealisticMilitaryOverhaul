using System;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x0200018E RID: 398
	[Serializable]
	public sealed class InsufficientMemoryException : OutOfMemoryException
	{
		// Token: 0x060010B0 RID: 4272 RVA: 0x000473EF File Offset: 0x000455EF
		public InsufficientMemoryException()
			: base(Exception.GetMessageFromNativeResources(Exception.ExceptionMessageKind.OutOfMemory))
		{
			base.SetErrorCode(-2146233027);
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x00047408 File Offset: 0x00045608
		public InsufficientMemoryException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233027);
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x0004741C File Offset: 0x0004561C
		public InsufficientMemoryException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233027);
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x00047431 File Offset: 0x00045631
		private InsufficientMemoryException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
