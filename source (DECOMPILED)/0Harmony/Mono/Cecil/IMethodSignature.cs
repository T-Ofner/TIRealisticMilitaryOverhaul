using System;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000233 RID: 563
	internal interface IMethodSignature : IMetadataTokenProvider
	{
		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000C44 RID: 3140
		// (set) Token: 0x06000C45 RID: 3141
		bool HasThis { get; set; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000C46 RID: 3142
		// (set) Token: 0x06000C47 RID: 3143
		bool ExplicitThis { get; set; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000C48 RID: 3144
		// (set) Token: 0x06000C49 RID: 3145
		MethodCallingConvention CallingConvention { get; set; }

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000C4A RID: 3146
		bool HasParameters { get; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000C4B RID: 3147
		Collection<ParameterDefinition> Parameters { get; }

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000C4C RID: 3148
		// (set) Token: 0x06000C4D RID: 3149
		TypeReference ReturnType { get; set; }

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000C4E RID: 3150
		MethodReturnType MethodReturnType { get; }
	}
}
