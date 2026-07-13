using System;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x0200056E RID: 1390
	[ComVisible(true)]
	public interface IIdentityPermissionFactory
	{
		// Token: 0x06003E5C RID: 15964
		IPermission CreateIdentityPermission(Evidence evidence);
	}
}
