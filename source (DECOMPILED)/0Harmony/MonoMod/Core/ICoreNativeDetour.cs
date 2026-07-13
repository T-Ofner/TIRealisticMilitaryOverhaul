using System;

namespace MonoMod.Core
{
	// Token: 0x020004BE RID: 1214
	internal interface ICoreNativeDetour : ICoreDetourBase, IDisposable
	{
		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06001A7B RID: 6779
		IntPtr Source { get; }

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001A7C RID: 6780
		IntPtr Target { get; }

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001A7D RID: 6781
		bool HasOrigEntrypoint { get; }

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001A7E RID: 6782
		IntPtr OrigEntrypoint { get; }
	}
}
