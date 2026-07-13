using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Core.Platforms.Runtimes
{
	// Token: 0x0200051D RID: 1309
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class FxCLR2Runtime : FxBaseRuntime
	{
		// Token: 0x06001CD2 RID: 7378 RVA: 0x0005DE6C File Offset: 0x0005C06C
		public FxCLR2Runtime(ISystem system)
		{
			this.system = system;
			Abi? abiCore = this.AbiCore;
			if (abiCore == null)
			{
				this.AbiCore = system.DefaultAbi;
			}
		}

		// Token: 0x040011C7 RID: 4551
		private readonly ISystem system;
	}
}
