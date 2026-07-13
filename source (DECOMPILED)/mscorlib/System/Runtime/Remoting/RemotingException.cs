using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Runtime.Remoting
{
	// Token: 0x02000759 RID: 1881
	[ComVisible(true)]
	[Serializable]
	public class RemotingException : SystemException
	{
		// Token: 0x06004DC1 RID: 19905 RVA: 0x000D9A84 File Offset: 0x000D7C84
		public RemotingException()
		{
		}

		// Token: 0x06004DC2 RID: 19906 RVA: 0x000C8163 File Offset: 0x000C6363
		public RemotingException(string message)
			: base(message)
		{
		}

		// Token: 0x06004DC3 RID: 19907 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected RemotingException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06004DC4 RID: 19908 RVA: 0x000C816C File Offset: 0x000C636C
		public RemotingException(string message, Exception InnerException)
			: base(message, InnerException)
		{
		}
	}
}
