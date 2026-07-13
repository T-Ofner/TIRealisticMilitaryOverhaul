using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Threading
{
	// Token: 0x02000487 RID: 1159
	[ComVisible(true)]
	[Serializable]
	public class ThreadInterruptedException : SystemException
	{
		// Token: 0x060036FB RID: 14075 RVA: 0x000C90BB File Offset: 0x000C72BB
		public ThreadInterruptedException()
			: base(Exception.GetMessageFromNativeResources(Exception.ExceptionMessageKind.ThreadInterrupted))
		{
			base.SetErrorCode(-2146233063);
		}

		// Token: 0x060036FC RID: 14076 RVA: 0x000C90D4 File Offset: 0x000C72D4
		public ThreadInterruptedException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233063);
		}

		// Token: 0x060036FD RID: 14077 RVA: 0x000C90E8 File Offset: 0x000C72E8
		public ThreadInterruptedException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233063);
		}

		// Token: 0x060036FE RID: 14078 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected ThreadInterruptedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
