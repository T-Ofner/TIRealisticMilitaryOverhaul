using System;

namespace Zenject
{
	// Token: 0x02000141 RID: 321
	public interface ISignal<TParam1, TParam2, TParam3> : ISignalBase
	{
		// Token: 0x060006D9 RID: 1753
		void Fire(TParam1 p1, TParam2 p2, TParam3 p3);

		// Token: 0x060006DA RID: 1754
		void Listen(Action<TParam1, TParam2, TParam3> listener);

		// Token: 0x060006DB RID: 1755
		void Unlisten(Action<TParam1, TParam2, TParam3> listener);
	}
}
