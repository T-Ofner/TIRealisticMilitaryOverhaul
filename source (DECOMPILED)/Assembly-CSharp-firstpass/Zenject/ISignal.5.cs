using System;

namespace Zenject
{
	// Token: 0x02000143 RID: 323
	public interface ISignal<TParam1, TParam2, TParam3, TParam4> : ISignalBase
	{
		// Token: 0x060006E3 RID: 1763
		void Fire(TParam1 p1, TParam2 p2, TParam3 p3, TParam4 p4);

		// Token: 0x060006E4 RID: 1764
		void Unlisten(Action<TParam1, TParam2, TParam3, TParam4> listener);

		// Token: 0x060006E5 RID: 1765
		void Listen(Action<TParam1, TParam2, TParam3, TParam4> listener);
	}
}
