using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020001E2 RID: 482
	[ComVisible(true)]
	[Serializable]
	public class TypeUnloadedException : SystemException
	{
		// Token: 0x0600160A RID: 5642 RVA: 0x00058D09 File Offset: 0x00056F09
		public TypeUnloadedException()
			: base(Environment.GetResourceString("Type had been unloaded."))
		{
			base.SetErrorCode(-2146234349);
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x00058D26 File Offset: 0x00056F26
		public TypeUnloadedException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146234349);
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x00058D3A File Offset: 0x00056F3A
		public TypeUnloadedException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146234349);
		}

		// Token: 0x0600160D RID: 5645 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected TypeUnloadedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
