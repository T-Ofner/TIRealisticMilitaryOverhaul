using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020001AC RID: 428
	[ComVisible(true)]
	[Serializable]
	public class OutOfMemoryException : SystemException
	{
		// Token: 0x060011F7 RID: 4599 RVA: 0x00049886 File Offset: 0x00047A86
		public OutOfMemoryException()
			: base(Exception.GetMessageFromNativeResources(Exception.ExceptionMessageKind.OutOfMemory))
		{
			base.SetErrorCode(-2147024882);
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x0004989F File Offset: 0x00047A9F
		public OutOfMemoryException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147024882);
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x000498B3 File Offset: 0x00047AB3
		public OutOfMemoryException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2147024882);
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected OutOfMemoryException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
