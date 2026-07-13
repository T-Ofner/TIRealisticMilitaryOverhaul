using System;

namespace System.Security.AccessControl
{
	// Token: 0x02000611 RID: 1553
	[Flags]
	public enum SecurityInfos
	{
		// Token: 0x04002216 RID: 8726
		Owner = 1,
		// Token: 0x04002217 RID: 8727
		Group = 2,
		// Token: 0x04002218 RID: 8728
		DiscretionaryAcl = 4,
		// Token: 0x04002219 RID: 8729
		SystemAcl = 8
	}
}
