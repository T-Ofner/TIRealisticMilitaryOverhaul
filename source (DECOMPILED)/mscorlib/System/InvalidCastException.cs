using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000192 RID: 402
	[ComVisible(true)]
	[Serializable]
	public class InvalidCastException : SystemException
	{
		// Token: 0x06001114 RID: 4372 RVA: 0x00047AA2 File Offset: 0x00045CA2
		public InvalidCastException()
			: base(Environment.GetResourceString("Specified cast is not valid."))
		{
			base.SetErrorCode(-2147467262);
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x00047ABF File Offset: 0x00045CBF
		public InvalidCastException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147467262);
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x00047AD3 File Offset: 0x00045CD3
		public InvalidCastException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2147467262);
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected InvalidCastException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x00047AE8 File Offset: 0x00045CE8
		public InvalidCastException(string message, int errorCode)
			: base(message)
		{
			base.SetErrorCode(errorCode);
		}
	}
}
