using System;

namespace Mono.Cecil
{
	// Token: 0x02000226 RID: 550
	[Flags]
	internal enum GenericParameterAttributes : ushort
	{
		// Token: 0x04000359 RID: 857
		VarianceMask = 3,
		// Token: 0x0400035A RID: 858
		NonVariant = 0,
		// Token: 0x0400035B RID: 859
		Covariant = 1,
		// Token: 0x0400035C RID: 860
		Contravariant = 2,
		// Token: 0x0400035D RID: 861
		SpecialConstraintMask = 28,
		// Token: 0x0400035E RID: 862
		ReferenceTypeConstraint = 4,
		// Token: 0x0400035F RID: 863
		NotNullableValueTypeConstraint = 8,
		// Token: 0x04000360 RID: 864
		DefaultConstructorConstraint = 16
	}
}
