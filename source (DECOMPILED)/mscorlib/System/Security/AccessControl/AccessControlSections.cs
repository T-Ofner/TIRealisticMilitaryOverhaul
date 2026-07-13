using System;

namespace System.Security.AccessControl
{
	// Token: 0x020005C4 RID: 1476
	[Flags]
	public enum AccessControlSections
	{
		// Token: 0x0400211C RID: 8476
		None = 0,
		// Token: 0x0400211D RID: 8477
		Audit = 1,
		// Token: 0x0400211E RID: 8478
		Access = 2,
		// Token: 0x0400211F RID: 8479
		Owner = 4,
		// Token: 0x04002120 RID: 8480
		Group = 8,
		// Token: 0x04002121 RID: 8481
		All = 15
	}
}
