using System;
using System.Runtime.CompilerServices;

namespace System.Threading.Tasks
{
	// Token: 0x020004B7 RID: 1207
	[FriendAccessAllowed]
	internal enum AsyncCausalityStatus
	{
		// Token: 0x04001D98 RID: 7576
		Started,
		// Token: 0x04001D99 RID: 7577
		Completed,
		// Token: 0x04001D9A RID: 7578
		Canceled,
		// Token: 0x04001D9B RID: 7579
		Error
	}
}
