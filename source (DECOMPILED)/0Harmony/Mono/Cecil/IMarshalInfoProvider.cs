using System;

namespace Mono.Cecil
{
	// Token: 0x0200022E RID: 558
	internal interface IMarshalInfoProvider : IMetadataTokenProvider
	{
		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000C33 RID: 3123
		bool HasMarshalInfo { get; }

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000C34 RID: 3124
		// (set) Token: 0x06000C35 RID: 3125
		MarshalInfo MarshalInfo { get; set; }
	}
}
