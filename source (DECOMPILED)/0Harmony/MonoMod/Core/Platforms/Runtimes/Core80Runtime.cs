using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Core.Platforms.Runtimes
{
	// Token: 0x02000517 RID: 1303
	internal class Core80Runtime : Core70Runtime
	{
		// Token: 0x06001CB3 RID: 7347 RVA: 0x0005D969 File Offset: 0x0005BB69
		[NullableContext(1)]
		public Core80Runtime(ISystem system, IArchitecture arch)
			: base(system, arch)
		{
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001CB4 RID: 7348 RVA: 0x0005D973 File Offset: 0x0005BB73
		protected override Guid ExpectedJitVersion
		{
			get
			{
				return Core80Runtime.JitVersionGuid;
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001CB5 RID: 7349 RVA: 0x0005D97A File Offset: 0x0005BB7A
		protected override int VtableIndexICorJitInfoAllocMem
		{
			get
			{
				return 154;
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001CB6 RID: 7350 RVA: 0x0005D981 File Offset: 0x0005BB81
		protected override int ICorJitInfoFullVtableCount
		{
			get
			{
				return 170;
			}
		}

		// Token: 0x040011BF RID: 4543
		private static readonly Guid JitVersionGuid = new Guid(1271838981U, 54608, 19037, 177, 235, 39, 111, byte.MaxValue, 104, 209, 131);
	}
}
