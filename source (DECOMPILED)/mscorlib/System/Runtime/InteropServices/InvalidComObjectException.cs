using System;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008E5 RID: 2277
	[ComVisible(true)]
	[Serializable]
	public class InvalidComObjectException : SystemException
	{
		// Token: 0x0600557A RID: 21882 RVA: 0x00129163 File Offset: 0x00127363
		public InvalidComObjectException()
			: base(Environment.GetResourceString("Attempt has been made to use a COM object that does not have a backing class factory."))
		{
			base.SetErrorCode(-2146233049);
		}

		// Token: 0x0600557B RID: 21883 RVA: 0x00129180 File Offset: 0x00127380
		public InvalidComObjectException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233049);
		}

		// Token: 0x0600557C RID: 21884 RVA: 0x00129194 File Offset: 0x00127394
		public InvalidComObjectException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233049);
		}

		// Token: 0x0600557D RID: 21885 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected InvalidComObjectException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
