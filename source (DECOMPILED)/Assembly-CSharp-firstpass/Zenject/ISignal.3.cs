using System;

namespace Zenject
{
	// Token: 0x0200013F RID: 319
	public interface ISignal<TParam1, TParam2> : ISignalBase
	{
		// Token: 0x060006CF RID: 1743
		void Fire(TParam1 p1, TParam2 p2);

		// Token: 0x060006D0 RID: 1744
		void Unlisten(Action<TParam1, TParam2> listener);

		// Token: 0x060006D1 RID: 1745
		void Listen(Action<TParam1, TParam2> listener);
	}
}
