using System;
using System.Runtime.Serialization;

namespace System.Threading
{
	// Token: 0x02000499 RID: 1177
	[Serializable]
	public sealed class ThreadStartException : SystemException
	{
		// Token: 0x06003771 RID: 14193 RVA: 0x000CA653 File Offset: 0x000C8853
		private ThreadStartException()
			: base(Environment.GetResourceString("Thread failed to start."))
		{
			base.SetErrorCode(-2146233051);
		}

		// Token: 0x06003772 RID: 14194 RVA: 0x000CA670 File Offset: 0x000C8870
		private ThreadStartException(Exception reason)
			: base(Environment.GetResourceString("Thread failed to start."), reason)
		{
			base.SetErrorCode(-2146233051);
		}

		// Token: 0x06003773 RID: 14195 RVA: 0x00031FC1 File Offset: 0x000301C1
		internal ThreadStartException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
