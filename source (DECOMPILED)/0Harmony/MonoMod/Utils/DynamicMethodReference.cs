using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Mono.Cecil;

namespace MonoMod.Utils
{
	// Token: 0x02000874 RID: 2164
	[NullableContext(1)]
	[Nullable(0)]
	internal class DynamicMethodReference : MethodReference
	{
		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06002BDA RID: 11226 RVA: 0x00093F84 File Offset: 0x00092184
		public MethodInfo DynamicMethod { get; }

		// Token: 0x06002BDB RID: 11227 RVA: 0x00093F8C File Offset: 0x0009218C
		public DynamicMethodReference(ModuleDefinition module, MethodInfo dm)
			: base("", Helpers.ThrowIfNull<ModuleDefinition>(module, "module").TypeSystem.Void)
		{
			this.DynamicMethod = dm;
		}
	}
}
