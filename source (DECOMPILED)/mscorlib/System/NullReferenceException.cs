using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020001A6 RID: 422
	[ComVisible(true)]
	[Serializable]
	public class NullReferenceException : SystemException
	{
		// Token: 0x060011B1 RID: 4529 RVA: 0x00048618 File Offset: 0x00046818
		public NullReferenceException()
			: base(Environment.GetResourceString("Object reference not set to an instance of an object."))
		{
			base.SetErrorCode(-2147467261);
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x00031F98 File Offset: 0x00030198
		public NullReferenceException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147467261);
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x00031FAC File Offset: 0x000301AC
		public NullReferenceException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2147467261);
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected NullReferenceException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
