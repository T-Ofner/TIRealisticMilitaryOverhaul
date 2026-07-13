using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000194 RID: 404
	[ComVisible(true)]
	[Serializable]
	public sealed class InvalidProgramException : SystemException
	{
		// Token: 0x0600111D RID: 4381 RVA: 0x00047B3E File Offset: 0x00045D3E
		public InvalidProgramException()
			: base(Environment.GetResourceString("Common Language Runtime detected an invalid program."))
		{
			base.SetErrorCode(-2146233030);
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x00047B5B File Offset: 0x00045D5B
		public InvalidProgramException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233030);
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x00047B6F File Offset: 0x00045D6F
		public InvalidProgramException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233030);
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x00031FC1 File Offset: 0x000301C1
		internal InvalidProgramException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
