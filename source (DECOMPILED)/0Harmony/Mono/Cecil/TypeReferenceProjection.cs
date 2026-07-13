using System;

namespace Mono.Cecil
{
	// Token: 0x02000296 RID: 662
	internal sealed class TypeReferenceProjection
	{
		// Token: 0x06001091 RID: 4241 RVA: 0x00032093 File Offset: 0x00030293
		public TypeReferenceProjection(TypeReference type, TypeReferenceTreatment treatment)
		{
			this.Name = type.Name;
			this.Namespace = type.Namespace;
			this.Scope = type.Scope;
			this.Treatment = treatment;
		}

		// Token: 0x040005D0 RID: 1488
		public readonly string Name;

		// Token: 0x040005D1 RID: 1489
		public readonly string Namespace;

		// Token: 0x040005D2 RID: 1490
		public readonly IMetadataScope Scope;

		// Token: 0x040005D3 RID: 1491
		public readonly TypeReferenceTreatment Treatment;
	}
}
