using System;
using System.Runtime.InteropServices;

namespace System.Security.Principal
{
	// Token: 0x02000620 RID: 1568
	[ComVisible(true)]
	public interface IIdentity
	{
		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x0600443D RID: 17469
		string AuthenticationType { get; }

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x0600443E RID: 17470
		bool IsAuthenticated { get; }

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x0600443F RID: 17471
		string Name { get; }
	}
}
