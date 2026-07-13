using System;

namespace Zenject
{
	// Token: 0x02000145 RID: 325
	public interface ISignalBase
	{
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060006ED RID: 1773
		int NumHandlers { get; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060006EE RID: 1774
		bool HasHandler { get; }
	}
}
