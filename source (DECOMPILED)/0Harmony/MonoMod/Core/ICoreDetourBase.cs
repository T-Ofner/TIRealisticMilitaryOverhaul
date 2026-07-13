using System;

namespace MonoMod.Core
{
	// Token: 0x020004BD RID: 1213
	internal interface ICoreDetourBase : IDisposable
	{
		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06001A78 RID: 6776
		bool IsApplied { get; }

		// Token: 0x06001A79 RID: 6777
		void Apply();

		// Token: 0x06001A7A RID: 6778
		void Undo();
	}
}
