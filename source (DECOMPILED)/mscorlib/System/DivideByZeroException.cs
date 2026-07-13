using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000150 RID: 336
	[ComVisible(true)]
	[Serializable]
	public class DivideByZeroException : ArithmeticException
	{
		// Token: 0x06000E6E RID: 3694 RVA: 0x0003C9D6 File Offset: 0x0003ABD6
		public DivideByZeroException()
			: base(Environment.GetResourceString("Attempted to divide by zero."))
		{
			base.SetErrorCode(-2147352558);
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x0003C9F3 File Offset: 0x0003ABF3
		public DivideByZeroException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147352558);
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x0003CA07 File Offset: 0x0003AC07
		public DivideByZeroException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2147352558);
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x0003CA1C File Offset: 0x0003AC1C
		protected DivideByZeroException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
