using System;

namespace Zenject
{
	// Token: 0x0200013B RID: 315
	public interface ISignal : ISignalBase
	{
		// Token: 0x060006BB RID: 1723
		void Fire();

		// Token: 0x060006BC RID: 1724
		void Listen(Action listener);

		// Token: 0x060006BD RID: 1725
		void Unlisten(Action listener);
	}
}
