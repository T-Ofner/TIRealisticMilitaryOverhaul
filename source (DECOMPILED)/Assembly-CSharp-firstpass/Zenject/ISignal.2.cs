using System;

namespace Zenject
{
	// Token: 0x0200013D RID: 317
	public interface ISignal<TParam1> : ISignalBase
	{
		// Token: 0x060006C5 RID: 1733
		void Fire(TParam1 p1);

		// Token: 0x060006C6 RID: 1734
		void Listen(Action<TParam1> listener);

		// Token: 0x060006C7 RID: 1735
		void Unlisten(Action<TParam1> listener);
	}
}
