using System;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004E0 RID: 1248
	internal interface IAllocatedMemory : IDisposable
	{
		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06001B76 RID: 7030
		bool IsExecutable { get; }

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06001B77 RID: 7031
		IntPtr BaseAddress { get; }

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06001B78 RID: 7032
		int Size { get; }

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06001B79 RID: 7033
		global::System.Span<byte> Memory { get; }
	}
}
