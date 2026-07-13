using System;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000277 RID: 631
	internal interface ISecurityDeclarationProvider : IMetadataTokenProvider
	{
		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000F5C RID: 3932
		bool HasSecurityDeclarations { get; }

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000F5D RID: 3933
		Collection<SecurityDeclaration> SecurityDeclarations { get; }
	}
}
