using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x0200019B RID: 411
	[ComVisible(true)]
	[Serializable]
	public class MemberAccessException : SystemException
	{
		// Token: 0x06001179 RID: 4473 RVA: 0x0004800B File Offset: 0x0004620B
		public MemberAccessException()
			: base(Environment.GetResourceString("Cannot access member."))
		{
			base.SetErrorCode(-2146233062);
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x00048028 File Offset: 0x00046228
		public MemberAccessException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233062);
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x0004803C File Offset: 0x0004623C
		public MemberAccessException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233062);
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected MemberAccessException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
