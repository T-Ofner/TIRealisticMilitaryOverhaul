using System;

namespace Mono.Cecil
{
	// Token: 0x02000231 RID: 561
	internal interface IMetadataScope : IMetadataTokenProvider
	{
		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000C3F RID: 3135
		MetadataScopeType MetadataScopeType { get; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000C40 RID: 3136
		// (set) Token: 0x06000C41 RID: 3137
		string Name { get; set; }
	}
}
