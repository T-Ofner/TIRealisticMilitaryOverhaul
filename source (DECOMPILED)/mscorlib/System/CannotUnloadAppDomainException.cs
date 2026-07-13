using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000136 RID: 310
	[ComVisible(true)]
	[Serializable]
	public class CannotUnloadAppDomainException : SystemException
	{
		// Token: 0x06000B37 RID: 2871 RVA: 0x00034C82 File Offset: 0x00032E82
		public CannotUnloadAppDomainException()
			: base(Environment.GetResourceString("Attempt to unload the AppDomain failed."))
		{
			base.SetErrorCode(-2146234347);
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x00034C9F File Offset: 0x00032E9F
		public CannotUnloadAppDomainException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146234347);
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x00034CB3 File Offset: 0x00032EB3
		public CannotUnloadAppDomainException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146234347);
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected CannotUnloadAppDomainException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
