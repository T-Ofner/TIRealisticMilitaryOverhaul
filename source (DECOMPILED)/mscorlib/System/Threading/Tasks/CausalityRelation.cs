using System;

namespace System.Threading.Tasks
{
	// Token: 0x020004B8 RID: 1208
	internal enum CausalityRelation
	{
		// Token: 0x04001D9D RID: 7581
		AssignDelegate,
		// Token: 0x04001D9E RID: 7582
		Join,
		// Token: 0x04001D9F RID: 7583
		Choice,
		// Token: 0x04001DA0 RID: 7584
		Cancel,
		// Token: 0x04001DA1 RID: 7585
		Error
	}
}
