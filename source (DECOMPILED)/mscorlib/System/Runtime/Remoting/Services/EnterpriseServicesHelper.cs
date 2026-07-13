using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Activation;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Proxies;

namespace System.Runtime.Remoting.Services
{
	// Token: 0x0200076A RID: 1898
	[ComVisible(true)]
	public sealed class EnterpriseServicesHelper
	{
		// Token: 0x06004E63 RID: 20067 RVA: 0x0011B579 File Offset: 0x00119779
		[ComVisible(true)]
		public static IConstructionReturnMessage CreateConstructionReturnMessage(IConstructionCallMessage ctorMsg, MarshalByRefObject retObj)
		{
			return new ConstructionResponse(retObj, null, ctorMsg);
		}

		// Token: 0x06004E64 RID: 20068 RVA: 0x00014B5A File Offset: 0x00012D5A
		[MonoTODO]
		public static void SwitchWrappers(RealProxy oldcp, RealProxy newcp)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06004E65 RID: 20069 RVA: 0x00014B5A File Offset: 0x00012D5A
		[MonoTODO]
		public static object WrapIUnknownWithComObject(IntPtr punk)
		{
			throw new NotSupportedException();
		}
	}
}
