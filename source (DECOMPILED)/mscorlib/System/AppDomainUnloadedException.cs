using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000123 RID: 291
	[ComVisible(true)]
	[Serializable]
	public class AppDomainUnloadedException : SystemException
	{
		// Token: 0x06000A32 RID: 2610 RVA: 0x00032550 File Offset: 0x00030750
		public AppDomainUnloadedException()
			: base(Environment.GetResourceString("Attempted to access an unloaded AppDomain."))
		{
			base.SetErrorCode(-2146234348);
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x0003256D File Offset: 0x0003076D
		public AppDomainUnloadedException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146234348);
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x00032581 File Offset: 0x00030781
		public AppDomainUnloadedException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146234348);
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected AppDomainUnloadedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
