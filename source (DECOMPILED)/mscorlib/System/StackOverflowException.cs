using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020001C1 RID: 449
	[ComVisible(true)]
	[Serializable]
	public sealed class StackOverflowException : SystemException
	{
		// Token: 0x06001332 RID: 4914 RVA: 0x0004DC14 File Offset: 0x0004BE14
		public StackOverflowException()
			: base(Environment.GetResourceString("Operation caused a stack overflow."))
		{
			base.SetErrorCode(-2147023895);
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x0004DC31 File Offset: 0x0004BE31
		public StackOverflowException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147023895);
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x0004DC45 File Offset: 0x0004BE45
		public StackOverflowException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2147023895);
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x00031FC1 File Offset: 0x000301C1
		internal StackOverflowException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
