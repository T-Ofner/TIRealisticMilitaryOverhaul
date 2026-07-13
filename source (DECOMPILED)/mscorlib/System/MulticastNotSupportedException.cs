using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020001A1 RID: 417
	[ComVisible(true)]
	[Serializable]
	public sealed class MulticastNotSupportedException : SystemException
	{
		// Token: 0x06001199 RID: 4505 RVA: 0x0004840D File Offset: 0x0004660D
		public MulticastNotSupportedException()
			: base(Environment.GetResourceString("Attempted to add multiple callbacks to a delegate that does not support multicast."))
		{
			base.SetErrorCode(-2146233068);
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x0004842A File Offset: 0x0004662A
		public MulticastNotSupportedException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233068);
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x0004843E File Offset: 0x0004663E
		public MulticastNotSupportedException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233068);
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x00031FC1 File Offset: 0x000301C1
		internal MulticastNotSupportedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
