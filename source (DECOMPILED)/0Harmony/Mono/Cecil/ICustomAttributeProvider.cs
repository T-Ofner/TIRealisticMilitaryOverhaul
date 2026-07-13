using System;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000229 RID: 553
	internal interface ICustomAttributeProvider : IMetadataTokenProvider
	{
		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000C27 RID: 3111
		Collection<CustomAttribute> CustomAttributes { get; }

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000C28 RID: 3112
		bool HasCustomAttributes { get; }
	}
}
