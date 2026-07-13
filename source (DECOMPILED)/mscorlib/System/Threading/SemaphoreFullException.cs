using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Threading
{
	// Token: 0x0200047C RID: 1148
	[ComVisible(false)]
	[TypeForwardedFrom("System, Version=2.0.0.0, Culture=Neutral, PublicKeyToken=b77a5c561934e089")]
	[Serializable]
	public class SemaphoreFullException : SystemException
	{
		// Token: 0x06003640 RID: 13888 RVA: 0x000C8151 File Offset: 0x000C6351
		public SemaphoreFullException()
			: base(Environment.GetResourceString("Adding the specified count to the semaphore would cause it to exceed its maximum count."))
		{
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x000C8163 File Offset: 0x000C6363
		public SemaphoreFullException(string message)
			: base(message)
		{
		}

		// Token: 0x06003642 RID: 13890 RVA: 0x000C816C File Offset: 0x000C636C
		public SemaphoreFullException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected SemaphoreFullException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
