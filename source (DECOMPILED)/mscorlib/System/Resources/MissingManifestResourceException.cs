using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Resources
{
	// Token: 0x020002A1 RID: 673
	[ComVisible(true)]
	[Serializable]
	public class MissingManifestResourceException : SystemException
	{
		// Token: 0x06001F00 RID: 7936 RVA: 0x00078B87 File Offset: 0x00076D87
		public MissingManifestResourceException()
			: base(Environment.GetResourceString("Unable to find manifest resource."))
		{
			base.SetErrorCode(-2146233038);
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x00078BA4 File Offset: 0x00076DA4
		public MissingManifestResourceException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233038);
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x00078BB8 File Offset: 0x00076DB8
		public MissingManifestResourceException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233038);
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected MissingManifestResourceException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
