using System;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x0200056B RID: 1387
	[ComVisible(true)]
	public interface IApplicationTrustManager : ISecurityEncodable
	{
		// Token: 0x06003E58 RID: 15960
		ApplicationTrust DetermineApplicationTrust(ActivationContext activationContext, TrustManagerContext context);
	}
}
