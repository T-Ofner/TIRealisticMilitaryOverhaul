using System;

namespace Mono.Cecil
{
	// Token: 0x02000298 RID: 664
	internal sealed class FieldDefinitionProjection
	{
		// Token: 0x06001093 RID: 4243 RVA: 0x000320F9 File Offset: 0x000302F9
		public FieldDefinitionProjection(FieldDefinition field, FieldDefinitionTreatment treatment)
		{
			this.Attributes = field.Attributes;
			this.Treatment = treatment;
		}

		// Token: 0x040005D8 RID: 1496
		public readonly FieldAttributes Attributes;

		// Token: 0x040005D9 RID: 1497
		public readonly FieldDefinitionTreatment Treatment;
	}
}
