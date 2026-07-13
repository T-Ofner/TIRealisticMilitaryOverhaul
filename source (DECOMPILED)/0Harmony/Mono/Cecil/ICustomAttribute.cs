using System;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x0200020F RID: 527
	internal interface ICustomAttribute
	{
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000ADB RID: 2779
		TypeReference AttributeType { get; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000ADC RID: 2780
		bool HasFields { get; }

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000ADD RID: 2781
		bool HasProperties { get; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000ADE RID: 2782
		bool HasConstructorArguments { get; }

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000ADF RID: 2783
		Collection<CustomAttributeNamedArgument> Fields { get; }

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000AE0 RID: 2784
		Collection<CustomAttributeNamedArgument> Properties { get; }

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000AE1 RID: 2785
		Collection<CustomAttributeArgument> ConstructorArguments { get; }
	}
}
