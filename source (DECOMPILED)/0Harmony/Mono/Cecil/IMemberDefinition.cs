using System;

namespace Mono.Cecil
{
	// Token: 0x0200022F RID: 559
	internal interface IMemberDefinition : ICustomAttributeProvider, IMetadataTokenProvider
	{
		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000C36 RID: 3126
		// (set) Token: 0x06000C37 RID: 3127
		string Name { get; set; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000C38 RID: 3128
		string FullName { get; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000C39 RID: 3129
		// (set) Token: 0x06000C3A RID: 3130
		bool IsSpecialName { get; set; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000C3B RID: 3131
		// (set) Token: 0x06000C3C RID: 3132
		bool IsRuntimeSpecialName { get; set; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000C3D RID: 3133
		// (set) Token: 0x06000C3E RID: 3134
		TypeDefinition DeclaringType { get; set; }
	}
}
