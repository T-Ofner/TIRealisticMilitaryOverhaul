using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000129 RID: 297
	[ComVisible(true)]
	[Serializable]
	public class ArithmeticException : SystemException
	{
		// Token: 0x06000A5D RID: 2653 RVA: 0x00032B6A File Offset: 0x00030D6A
		public ArithmeticException()
			: base(Environment.GetResourceString("Overflow or underflow in the arithmetic operation."))
		{
			base.SetErrorCode(-2147024362);
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x00032B87 File Offset: 0x00030D87
		public ArithmeticException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147024362);
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x00032B9B File Offset: 0x00030D9B
		public ArithmeticException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2147024362);
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected ArithmeticException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
