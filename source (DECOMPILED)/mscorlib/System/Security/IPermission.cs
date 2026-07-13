using System;
using System.Runtime.InteropServices;

namespace System.Security
{
	// Token: 0x02000540 RID: 1344
	[ComVisible(true)]
	public interface IPermission : ISecurityEncodable
	{
		// Token: 0x06003C81 RID: 15489
		IPermission Copy();

		// Token: 0x06003C82 RID: 15490
		void Demand();

		// Token: 0x06003C83 RID: 15491
		IPermission Intersect(IPermission target);

		// Token: 0x06003C84 RID: 15492
		bool IsSubsetOf(IPermission target);

		// Token: 0x06003C85 RID: 15493
		IPermission Union(IPermission target);
	}
}
