using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Security
{
	// Token: 0x02000552 RID: 1362
	[ComVisible(true)]
	[Serializable]
	public class VerificationException : SystemException
	{
		// Token: 0x06003D56 RID: 15702 RVA: 0x000D9A84 File Offset: 0x000D7C84
		public VerificationException()
		{
		}

		// Token: 0x06003D57 RID: 15703 RVA: 0x000C8163 File Offset: 0x000C6363
		public VerificationException(string message)
			: base(message)
		{
		}

		// Token: 0x06003D58 RID: 15704 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected VerificationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06003D59 RID: 15705 RVA: 0x000C816C File Offset: 0x000C636C
		public VerificationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
