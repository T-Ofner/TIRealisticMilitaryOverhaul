using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x0200018C RID: 396
	[ComVisible(true)]
	[Serializable]
	public sealed class IndexOutOfRangeException : SystemException
	{
		// Token: 0x060010A8 RID: 4264 RVA: 0x00047363 File Offset: 0x00045563
		public IndexOutOfRangeException()
			: base(Environment.GetResourceString("Index was outside the bounds of the array."))
		{
			base.SetErrorCode(-2146233080);
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x00047380 File Offset: 0x00045580
		public IndexOutOfRangeException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233080);
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x00047394 File Offset: 0x00045594
		public IndexOutOfRangeException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233080);
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x00031FC1 File Offset: 0x000301C1
		internal IndexOutOfRangeException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
