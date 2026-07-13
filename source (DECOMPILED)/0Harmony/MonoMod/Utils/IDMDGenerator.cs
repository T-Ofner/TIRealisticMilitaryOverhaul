using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils
{
	// Token: 0x02000851 RID: 2129
	[NullableContext(1)]
	internal interface IDMDGenerator
	{
		// Token: 0x06002B34 RID: 11060
		MethodInfo Generate(DynamicMethodDefinition dmd, [Nullable(2)] object context);
	}
}
