using System;
using System.Runtime.CompilerServices;
using Mono.Cecil;

namespace MonoMod
{
	// Token: 0x020004B8 RID: 1208
	internal static class <1e2275ac-d19d-4a28-b6b9-9eaed3966103>MultiTargetShims
	{
		// Token: 0x06001A72 RID: 6770 RVA: 0x00055752 File Offset: 0x00053952
		[NullableContext(1)]
		public static TypeReference GetConstraintType(this GenericParameterConstraint constraint)
		{
			return constraint.ConstraintType;
		}
	}
}
