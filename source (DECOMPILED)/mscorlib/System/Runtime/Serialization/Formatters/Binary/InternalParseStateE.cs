using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000728 RID: 1832
	[Serializable]
	internal enum InternalParseStateE
	{
		// Token: 0x04002843 RID: 10307
		Initial,
		// Token: 0x04002844 RID: 10308
		Object,
		// Token: 0x04002845 RID: 10309
		Member,
		// Token: 0x04002846 RID: 10310
		MemberChild
	}
}
