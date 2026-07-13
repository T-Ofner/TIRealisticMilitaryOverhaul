using System;

namespace Mono.Cecil
{
	// Token: 0x02000299 RID: 665
	internal sealed class CustomAttributeValueProjection
	{
		// Token: 0x06001094 RID: 4244 RVA: 0x00032114 File Offset: 0x00030314
		public CustomAttributeValueProjection(AttributeTargets targets, CustomAttributeValueTreatment treatment)
		{
			this.Targets = targets;
			this.Treatment = treatment;
		}

		// Token: 0x040005DA RID: 1498
		public readonly AttributeTargets Targets;

		// Token: 0x040005DB RID: 1499
		public readonly CustomAttributeValueTreatment Treatment;
	}
}
