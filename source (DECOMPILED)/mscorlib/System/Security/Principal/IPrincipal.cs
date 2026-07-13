using System;
using System.Runtime.InteropServices;

namespace System.Security.Principal
{
	// Token: 0x02000621 RID: 1569
	[ComVisible(true)]
	public interface IPrincipal
	{
		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06004440 RID: 17472
		IIdentity Identity { get; }

		// Token: 0x06004441 RID: 17473
		bool IsInRole(string role);
	}
}
