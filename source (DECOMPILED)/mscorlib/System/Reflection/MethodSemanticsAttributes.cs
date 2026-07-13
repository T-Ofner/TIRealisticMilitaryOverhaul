using System;

namespace System.Reflection
{
	// Token: 0x020002EA RID: 746
	[Flags]
	[Serializable]
	internal enum MethodSemanticsAttributes
	{
		// Token: 0x0400121F RID: 4639
		Setter = 1,
		// Token: 0x04001220 RID: 4640
		Getter = 2,
		// Token: 0x04001221 RID: 4641
		Other = 4,
		// Token: 0x04001222 RID: 4642
		AddOn = 8,
		// Token: 0x04001223 RID: 4643
		RemoveOn = 16,
		// Token: 0x04001224 RID: 4644
		Fire = 32
	}
}
