using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Security.Policy
{
	// Token: 0x02000574 RID: 1396
	[ComVisible(true)]
	[Serializable]
	public class PolicyException : SystemException
	{
		// Token: 0x06003E83 RID: 16003 RVA: 0x000DFF0C File Offset: 0x000DE10C
		public PolicyException()
			: base(Locale.GetText("Cannot run because of policy."))
		{
		}

		// Token: 0x06003E84 RID: 16004 RVA: 0x000C8163 File Offset: 0x000C6363
		public PolicyException(string message)
			: base(message)
		{
		}

		// Token: 0x06003E85 RID: 16005 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected PolicyException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06003E86 RID: 16006 RVA: 0x000C816C File Offset: 0x000C636C
		public PolicyException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
