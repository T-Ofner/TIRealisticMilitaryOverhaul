using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000193 RID: 403
	[ComVisible(true)]
	[Serializable]
	public class InvalidOperationException : SystemException
	{
		// Token: 0x06001119 RID: 4377 RVA: 0x00047AF8 File Offset: 0x00045CF8
		public InvalidOperationException()
			: base(Environment.GetResourceString("Operation is not valid due to the current state of the object."))
		{
			base.SetErrorCode(-2146233079);
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x00047B15 File Offset: 0x00045D15
		public InvalidOperationException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233079);
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x00047B29 File Offset: 0x00045D29
		public InvalidOperationException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233079);
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected InvalidOperationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
