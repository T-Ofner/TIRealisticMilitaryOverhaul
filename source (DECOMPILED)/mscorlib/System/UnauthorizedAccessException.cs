using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020001E6 RID: 486
	[ComVisible(true)]
	[Serializable]
	public class UnauthorizedAccessException : SystemException
	{
		// Token: 0x0600166D RID: 5741 RVA: 0x000592EF File Offset: 0x000574EF
		public UnauthorizedAccessException()
			: base(Environment.GetResourceString("Attempted to perform an unauthorized operation."))
		{
			base.SetErrorCode(-2147024891);
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x0005930C File Offset: 0x0005750C
		public UnauthorizedAccessException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147024891);
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x00059320 File Offset: 0x00057520
		public UnauthorizedAccessException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2147024891);
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected UnauthorizedAccessException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
