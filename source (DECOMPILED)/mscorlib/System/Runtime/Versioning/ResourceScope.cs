using System;

namespace System.Runtime.Versioning
{
	// Token: 0x020006C2 RID: 1730
	[Flags]
	public enum ResourceScope
	{
		// Token: 0x0400268E RID: 9870
		None = 0,
		// Token: 0x0400268F RID: 9871
		Machine = 1,
		// Token: 0x04002690 RID: 9872
		Process = 2,
		// Token: 0x04002691 RID: 9873
		AppDomain = 4,
		// Token: 0x04002692 RID: 9874
		Library = 8,
		// Token: 0x04002693 RID: 9875
		Private = 16,
		// Token: 0x04002694 RID: 9876
		Assembly = 32
	}
}
