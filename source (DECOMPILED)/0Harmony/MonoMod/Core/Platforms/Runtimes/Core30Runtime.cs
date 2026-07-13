using System;
using System.Runtime.CompilerServices;
using MonoMod.Core.Interop;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Runtimes
{
	// Token: 0x0200050E RID: 1294
	[NullableContext(1)]
	[Nullable(0)]
	internal class Core30Runtime : Core21Runtime
	{
		// Token: 0x06001C8F RID: 7311 RVA: 0x0005D110 File Offset: 0x0005B310
		public Core30Runtime(ISystem system)
			: base(system)
		{
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06001C90 RID: 7312 RVA: 0x0005D119 File Offset: 0x0005B319
		protected override Guid ExpectedJitVersion
		{
			get
			{
				return Core30Runtime.JitVersionGuid;
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06001C91 RID: 7313 RVA: 0x0005C679 File Offset: 0x0005A879
		protected override CoreCLR.InvokeCompileMethodPtr InvokeCompileMethodPtr
		{
			get
			{
				return CoreCLR.V21.InvokeCompileMethodPtr;
			}
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x0005C680 File Offset: 0x0005A880
		protected override Delegate CastCompileHookToRealType(Delegate del)
		{
			return del.CastDelegate<CoreCLR.V21.CompileMethodDelegate>();
		}

		// Token: 0x040011A1 RID: 4513
		private static readonly Guid JitVersionGuid = new Guid(3590962897U, 30769, 18940, 189, 73, 182, 240, 84, 221, 77, 70);
	}
}
