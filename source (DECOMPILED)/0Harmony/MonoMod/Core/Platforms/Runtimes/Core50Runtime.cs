using System;
using System.Runtime.CompilerServices;
using MonoMod.Core.Interop;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Runtimes
{
	// Token: 0x02000510 RID: 1296
	[NullableContext(1)]
	[Nullable(0)]
	internal class Core50Runtime : Core31Runtime
	{
		// Token: 0x06001C97 RID: 7319 RVA: 0x0005D16B File Offset: 0x0005B36B
		public Core50Runtime(ISystem system)
			: base(system)
		{
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06001C98 RID: 7320 RVA: 0x0005D174 File Offset: 0x0005B374
		protected override Guid ExpectedJitVersion
		{
			get
			{
				return Core50Runtime.JitVersionGuid;
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06001C99 RID: 7321 RVA: 0x0001BC03 File Offset: 0x00019E03
		protected override int VtableIndexICorJitCompilerGetVersionGuid
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06001C9A RID: 7322 RVA: 0x0005C679 File Offset: 0x0005A879
		protected override CoreCLR.InvokeCompileMethodPtr InvokeCompileMethodPtr
		{
			get
			{
				return CoreCLR.V21.InvokeCompileMethodPtr;
			}
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x0005C680 File Offset: 0x0005A880
		protected override Delegate CastCompileHookToRealType(Delegate del)
		{
			return del.CastDelegate<CoreCLR.V21.CompileMethodDelegate>();
		}

		// Token: 0x040011A2 RID: 4514
		private static readonly Guid JitVersionGuid = new Guid(2783888292U, 16758, 17319, 140, 43, 160, 91, 85, 29, 79, 73);
	}
}
