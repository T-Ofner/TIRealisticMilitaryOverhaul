using System;

namespace Mono.Cecil
{
	// Token: 0x0200022D RID: 557
	internal interface IGenericContext
	{
		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000C30 RID: 3120
		bool IsDefinition { get; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000C31 RID: 3121
		IGenericParameterProvider Type { get; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000C32 RID: 3122
		IGenericParameterProvider Method { get; }
	}
}
