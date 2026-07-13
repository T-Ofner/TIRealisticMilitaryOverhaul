using System;
using System.Runtime.CompilerServices;
using MonoMod.Core.Interop;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Runtimes
{
	// Token: 0x0200050F RID: 1295
	[NullableContext(1)]
	[Nullable(0)]
	internal class Core31Runtime : Core30Runtime
	{
		// Token: 0x06001C94 RID: 7316 RVA: 0x0005D162 File Offset: 0x0005B362
		public Core31Runtime(ISystem system)
			: base(system)
		{
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06001C95 RID: 7317 RVA: 0x0005C679 File Offset: 0x0005A879
		protected override CoreCLR.InvokeCompileMethodPtr InvokeCompileMethodPtr
		{
			get
			{
				return CoreCLR.V21.InvokeCompileMethodPtr;
			}
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x0005C680 File Offset: 0x0005A880
		protected override Delegate CastCompileHookToRealType(Delegate del)
		{
			return del.CastDelegate<CoreCLR.V21.CompileMethodDelegate>();
		}
	}
}
