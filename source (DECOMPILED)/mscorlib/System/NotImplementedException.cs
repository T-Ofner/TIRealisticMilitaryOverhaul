using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020001A4 RID: 420
	[ComVisible(true)]
	[Serializable]
	public class NotImplementedException : SystemException
	{
		// Token: 0x060011A9 RID: 4521 RVA: 0x0004858C File Offset: 0x0004678C
		public NotImplementedException()
			: base(Environment.GetResourceString("The method or operation is not implemented."))
		{
			base.SetErrorCode(-2147467263);
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x000485A9 File Offset: 0x000467A9
		public NotImplementedException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147467263);
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x000485BD File Offset: 0x000467BD
		public NotImplementedException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2147467263);
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected NotImplementedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
