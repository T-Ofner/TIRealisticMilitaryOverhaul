using System;
using System.Runtime.InteropServices;

namespace System.Security
{
	// Token: 0x02000543 RID: 1347
	[ComVisible(true)]
	public interface IStackWalk
	{
		// Token: 0x06003C8A RID: 15498
		void Assert();

		// Token: 0x06003C8B RID: 15499
		void Demand();

		// Token: 0x06003C8C RID: 15500
		void Deny();

		// Token: 0x06003C8D RID: 15501
		void PermitOnly();
	}
}
