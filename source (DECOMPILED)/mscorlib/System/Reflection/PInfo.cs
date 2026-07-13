using System;

namespace System.Reflection
{
	// Token: 0x02000333 RID: 819
	[Flags]
	internal enum PInfo
	{
		// Token: 0x0400135C RID: 4956
		Attributes = 1,
		// Token: 0x0400135D RID: 4957
		GetMethod = 2,
		// Token: 0x0400135E RID: 4958
		SetMethod = 4,
		// Token: 0x0400135F RID: 4959
		ReflectedType = 8,
		// Token: 0x04001360 RID: 4960
		DeclaringType = 16,
		// Token: 0x04001361 RID: 4961
		Name = 32
	}
}
