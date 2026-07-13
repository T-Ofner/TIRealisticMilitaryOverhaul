using System;

namespace System.Threading
{
	// Token: 0x02000485 RID: 1157
	[Serializable]
	internal enum StackCrawlMark
	{
		// Token: 0x04001CE5 RID: 7397
		LookForMe,
		// Token: 0x04001CE6 RID: 7398
		LookForMyCaller,
		// Token: 0x04001CE7 RID: 7399
		LookForMyCallersCaller,
		// Token: 0x04001CE8 RID: 7400
		LookForThread
	}
}
