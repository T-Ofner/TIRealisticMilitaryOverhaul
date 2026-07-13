using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Threading
{
	// Token: 0x0200049B RID: 1179
	[ComVisible(true)]
	[Serializable]
	public class ThreadStateException : SystemException
	{
		// Token: 0x06003774 RID: 14196 RVA: 0x000CA68E File Offset: 0x000C888E
		public ThreadStateException()
			: base(Environment.GetResourceString("Thread was in an invalid state for the operation being executed."))
		{
			base.SetErrorCode(-2146233056);
		}

		// Token: 0x06003775 RID: 14197 RVA: 0x000CA6AB File Offset: 0x000C88AB
		public ThreadStateException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233056);
		}

		// Token: 0x06003776 RID: 14198 RVA: 0x000CA6BF File Offset: 0x000C88BF
		public ThreadStateException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233056);
		}

		// Token: 0x06003777 RID: 14199 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected ThreadStateException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
