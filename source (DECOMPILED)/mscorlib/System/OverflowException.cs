using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020001AD RID: 429
	[ComVisible(true)]
	[Serializable]
	public class OverflowException : ArithmeticException
	{
		// Token: 0x060011FB RID: 4603 RVA: 0x000498C8 File Offset: 0x00047AC8
		public OverflowException()
			: base(Environment.GetResourceString("Arithmetic operation resulted in an overflow."))
		{
			base.SetErrorCode(-2146233066);
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x000498E5 File Offset: 0x00047AE5
		public OverflowException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233066);
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x000498F9 File Offset: 0x00047AF9
		public OverflowException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233066);
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x0003CA1C File Offset: 0x0003AC1C
		protected OverflowException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
