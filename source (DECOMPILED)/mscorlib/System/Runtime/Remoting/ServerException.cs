using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Runtime.Remoting
{
	// Token: 0x0200075D RID: 1885
	[ComVisible(true)]
	[Serializable]
	public class ServerException : SystemException
	{
		// Token: 0x06004E07 RID: 19975 RVA: 0x000D9A84 File Offset: 0x000D7C84
		public ServerException()
		{
		}

		// Token: 0x06004E08 RID: 19976 RVA: 0x000C8163 File Offset: 0x000C6363
		public ServerException(string message)
			: base(message)
		{
		}

		// Token: 0x06004E09 RID: 19977 RVA: 0x000C816C File Offset: 0x000C636C
		public ServerException(string message, Exception InnerException)
			: base(message, InnerException)
		{
		}

		// Token: 0x06004E0A RID: 19978 RVA: 0x00031FC1 File Offset: 0x000301C1
		internal ServerException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
