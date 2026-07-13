using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020001CD RID: 461
	[ComVisible(true)]
	[Serializable]
	public class TimeoutException : SystemException
	{
		// Token: 0x06001432 RID: 5170 RVA: 0x00051CEE File Offset: 0x0004FEEE
		public TimeoutException()
			: base(Environment.GetResourceString("The operation has timed out."))
		{
			base.SetErrorCode(-2146233083);
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x00051D0B File Offset: 0x0004FF0B
		public TimeoutException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233083);
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x00051D1F File Offset: 0x0004FF1F
		public TimeoutException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233083);
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected TimeoutException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
