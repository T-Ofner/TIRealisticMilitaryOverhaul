using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Runtime.Remoting
{
	// Token: 0x0200075C RID: 1884
	[ComVisible(true)]
	[Serializable]
	public class RemotingTimeoutException : RemotingException
	{
		// Token: 0x06004E03 RID: 19971 RVA: 0x0011A4A1 File Offset: 0x001186A1
		public RemotingTimeoutException()
		{
		}

		// Token: 0x06004E04 RID: 19972 RVA: 0x0011A4A9 File Offset: 0x001186A9
		public RemotingTimeoutException(string message)
			: base(message)
		{
		}

		// Token: 0x06004E05 RID: 19973 RVA: 0x0011A4B2 File Offset: 0x001186B2
		public RemotingTimeoutException(string message, Exception InnerException)
			: base(message, InnerException)
		{
		}

		// Token: 0x06004E06 RID: 19974 RVA: 0x0011A4BC File Offset: 0x001186BC
		internal RemotingTimeoutException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
