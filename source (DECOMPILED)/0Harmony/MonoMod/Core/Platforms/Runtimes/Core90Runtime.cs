using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Core.Platforms.Runtimes
{
	// Token: 0x02000518 RID: 1304
	internal class Core90Runtime : Core80Runtime
	{
		// Token: 0x06001CB8 RID: 7352 RVA: 0x0005D9CD File Offset: 0x0005BBCD
		[NullableContext(1)]
		public Core90Runtime(ISystem system, IArchitecture arch)
			: base(system, arch)
		{
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001CB9 RID: 7353 RVA: 0x0005D9D7 File Offset: 0x0005BBD7
		protected override Guid ExpectedJitVersion
		{
			get
			{
				return Core90Runtime.JitVersionGuid;
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001CBA RID: 7354 RVA: 0x0005D9DE File Offset: 0x0005BBDE
		protected override int VtableIndexICorJitInfoAllocMem
		{
			get
			{
				return 158;
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001CBB RID: 7355 RVA: 0x0005D9E5 File Offset: 0x0005BBE5
		protected override int ICorJitInfoFullVtableCount
		{
			get
			{
				return 174;
			}
		}

		// Token: 0x040011C0 RID: 4544
		private static readonly Guid JitVersionGuid = new Guid(3592522360U, 39476, 19567, 141, 181, 7, 122, 6, 2, 47, 174);
	}
}
