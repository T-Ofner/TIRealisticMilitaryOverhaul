using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000AF RID: 175
	[Flags]
	public enum ImplicitUseKindFlags
	{
		// Token: 0x040001FA RID: 506
		Default = 7,
		// Token: 0x040001FB RID: 507
		Access = 1,
		// Token: 0x040001FC RID: 508
		Assign = 2,
		// Token: 0x040001FD RID: 509
		InstantiatedWithFixedConstructorSignature = 4,
		// Token: 0x040001FE RID: 510
		InstantiatedNoFixedConstructorSignature = 8
	}
}
