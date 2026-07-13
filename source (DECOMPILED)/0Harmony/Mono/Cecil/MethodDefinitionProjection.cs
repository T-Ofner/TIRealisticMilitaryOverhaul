using System;

namespace Mono.Cecil
{
	// Token: 0x02000297 RID: 663
	internal sealed class MethodDefinitionProjection
	{
		// Token: 0x06001092 RID: 4242 RVA: 0x000320C6 File Offset: 0x000302C6
		public MethodDefinitionProjection(MethodDefinition method, MethodDefinitionTreatment treatment)
		{
			this.Attributes = method.Attributes;
			this.ImplAttributes = method.ImplAttributes;
			this.Name = method.Name;
			this.Treatment = treatment;
		}

		// Token: 0x040005D4 RID: 1492
		public readonly MethodAttributes Attributes;

		// Token: 0x040005D5 RID: 1493
		public readonly MethodImplAttributes ImplAttributes;

		// Token: 0x040005D6 RID: 1494
		public readonly string Name;

		// Token: 0x040005D7 RID: 1495
		public readonly MethodDefinitionTreatment Treatment;
	}
}
