using System;
using System.Runtime.CompilerServices;
using MonoMod.Core.Interop;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Runtimes
{
	// Token: 0x02000511 RID: 1297
	[NullableContext(1)]
	[Nullable(0)]
	internal class Core60Runtime : Core50Runtime
	{
		// Token: 0x06001C9D RID: 7325 RVA: 0x0005D1B8 File Offset: 0x0005B3B8
		public Core60Runtime(ISystem system)
			: base(system)
		{
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06001C9E RID: 7326 RVA: 0x0005D1C1 File Offset: 0x0005B3C1
		protected override Guid ExpectedJitVersion
		{
			get
			{
				return Core60Runtime.JitVersionGuid;
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06001C9F RID: 7327 RVA: 0x0005D1C8 File Offset: 0x0005B3C8
		protected override CoreCLR.InvokeCompileMethodPtr InvokeCompileMethodPtr
		{
			get
			{
				return CoreCLR.V60.InvokeCompileMethodPtr;
			}
		}

		// Token: 0x06001CA0 RID: 7328 RVA: 0x0005D1CF File Offset: 0x0005B3CF
		protected override Delegate CastCompileHookToRealType(Delegate del)
		{
			return del.CastDelegate<CoreCLR.V60.CompileMethodDelegate>();
		}

		// Token: 0x040011A3 RID: 4515
		private static readonly Guid JitVersionGuid = new Guid(1590910040U, 34171, 18653, 168, 24, 124, 1, 54, 220, 159, 115);
	}
}
