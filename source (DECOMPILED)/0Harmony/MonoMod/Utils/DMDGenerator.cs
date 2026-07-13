using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

namespace MonoMod.Utils
{
	// Token: 0x02000852 RID: 2130
	[NullableContext(1)]
	[Nullable(0)]
	internal abstract class DMDGenerator<[Nullable(0)] TSelf> : IDMDGenerator where TSelf : DMDGenerator<TSelf>, new()
	{
		// Token: 0x06002B35 RID: 11061
		protected abstract MethodInfo GenerateCore(DynamicMethodDefinition dmd, [Nullable(2)] object context);

		// Token: 0x06002B36 RID: 11062 RVA: 0x0008F123 File Offset: 0x0008D323
		MethodInfo IDMDGenerator.Generate(DynamicMethodDefinition dmd, [Nullable(2)] object context)
		{
			return DMDGenerator<TSelf>.Postbuild(this.GenerateCore(dmd, context));
		}

		// Token: 0x06002B37 RID: 11063 RVA: 0x0008F132 File Offset: 0x0008D332
		public static MethodInfo Generate(DynamicMethodDefinition dmd, [Nullable(2)] object context = null)
		{
			TSelf tself;
			if ((tself = DMDGenerator<TSelf>.Instance) == null)
			{
				tself = (DMDGenerator<TSelf>.Instance = new TSelf());
			}
			return DMDGenerator<TSelf>.Postbuild(tself.GenerateCore(dmd, context));
		}

		// Token: 0x06002B38 RID: 11064 RVA: 0x0008F160 File Offset: 0x0008D360
		internal static MethodInfo Postbuild(MethodInfo mi)
		{
			if (PlatformDetection.Runtime == RuntimeKind.Mono && !(mi is DynamicMethod) && mi.DeclaringType != null)
			{
				Module module = mi.Module;
				if (module == null)
				{
					return mi;
				}
				Assembly assembly = module.Assembly;
				if (assembly.GetType() == null)
				{
					return mi;
				}
				assembly.SetMonoCorlibInternal(true);
			}
			return mi;
		}

		// Token: 0x04003990 RID: 14736
		[Nullable(2)]
		private static TSelf Instance;
	}
}
