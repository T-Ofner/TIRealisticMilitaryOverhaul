using System;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x0200022A RID: 554
	internal interface IGenericInstance : IMetadataTokenProvider
	{
		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000C29 RID: 3113
		bool HasGenericArguments { get; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000C2A RID: 3114
		Collection<TypeReference> GenericArguments { get; }
	}
}
