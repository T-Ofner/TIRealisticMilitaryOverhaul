using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002EF RID: 751
	[ComVisible(true)]
	[Flags]
	[Serializable]
	public enum MemberTypes
	{
		// Token: 0x04001247 RID: 4679
		Constructor = 1,
		// Token: 0x04001248 RID: 4680
		Event = 2,
		// Token: 0x04001249 RID: 4681
		Field = 4,
		// Token: 0x0400124A RID: 4682
		Method = 8,
		// Token: 0x0400124B RID: 4683
		Property = 16,
		// Token: 0x0400124C RID: 4684
		TypeInfo = 32,
		// Token: 0x0400124D RID: 4685
		Custom = 64,
		// Token: 0x0400124E RID: 4686
		NestedType = 128,
		// Token: 0x0400124F RID: 4687
		All = 191
	}
}
