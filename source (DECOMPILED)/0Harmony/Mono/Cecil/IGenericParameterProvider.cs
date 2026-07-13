using System;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x0200022B RID: 555
	internal interface IGenericParameterProvider : IMetadataTokenProvider
	{
		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000C2B RID: 3115
		bool HasGenericParameters { get; }

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000C2C RID: 3116
		bool IsDefinition { get; }

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000C2D RID: 3117
		ModuleDefinition Module { get; }

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000C2E RID: 3118
		Collection<GenericParameter> GenericParameters { get; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000C2F RID: 3119
		GenericParameterType GenericParameterType { get; }
	}
}
