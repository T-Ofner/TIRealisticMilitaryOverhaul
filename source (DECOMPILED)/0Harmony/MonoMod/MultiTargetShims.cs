using System;
using System.Runtime.CompilerServices;
using Mono.Cecil;

namespace MonoMod
{
	// Token: 0x020007E4 RID: 2020
	internal static class MultiTargetShims
	{
		// Token: 0x0600261B RID: 9755 RVA: 0x00055752 File Offset: 0x00053952
		[NullableContext(1)]
		public static TypeReference GetConstraintType(this GenericParameterConstraint constraint)
		{
			return constraint.ConstraintType;
		}
	}
}
