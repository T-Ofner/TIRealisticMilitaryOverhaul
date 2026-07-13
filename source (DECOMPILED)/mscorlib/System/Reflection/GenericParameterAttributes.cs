using System;

namespace System.Reflection
{
	// Token: 0x020002DE RID: 734
	[Flags]
	public enum GenericParameterAttributes
	{
		// Token: 0x040011BF RID: 4543
		None = 0,
		// Token: 0x040011C0 RID: 4544
		VarianceMask = 3,
		// Token: 0x040011C1 RID: 4545
		Covariant = 1,
		// Token: 0x040011C2 RID: 4546
		Contravariant = 2,
		// Token: 0x040011C3 RID: 4547
		SpecialConstraintMask = 28,
		// Token: 0x040011C4 RID: 4548
		ReferenceTypeConstraint = 4,
		// Token: 0x040011C5 RID: 4549
		NotNullableValueTypeConstraint = 8,
		// Token: 0x040011C6 RID: 4550
		DefaultConstructorConstraint = 16
	}
}
