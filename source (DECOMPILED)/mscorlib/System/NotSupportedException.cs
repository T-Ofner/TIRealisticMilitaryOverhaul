using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020001A5 RID: 421
	[ComVisible(true)]
	[Serializable]
	public class NotSupportedException : SystemException
	{
		// Token: 0x060011AD RID: 4525 RVA: 0x000485D2 File Offset: 0x000467D2
		public NotSupportedException()
			: base(Environment.GetResourceString("Specified method is not supported."))
		{
			base.SetErrorCode(-2146233067);
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x000485EF File Offset: 0x000467EF
		public NotSupportedException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233067);
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x00048603 File Offset: 0x00046803
		public NotSupportedException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233067);
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected NotSupportedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
