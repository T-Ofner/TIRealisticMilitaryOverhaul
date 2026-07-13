using System;

namespace Mono.Cecil
{
	// Token: 0x02000228 RID: 552
	internal interface IConstantProvider : IMetadataTokenProvider
	{
		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000C23 RID: 3107
		// (set) Token: 0x06000C24 RID: 3108
		bool HasConstant { get; set; }

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000C25 RID: 3109
		// (set) Token: 0x06000C26 RID: 3110
		object Constant { get; set; }
	}
}
