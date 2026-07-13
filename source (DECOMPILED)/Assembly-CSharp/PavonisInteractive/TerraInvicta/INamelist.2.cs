using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006F2 RID: 1778
	public interface INamelist<in TKey> : INamelist where TKey : INamelistKey<TKey>
	{
		// Token: 0x06002A39 RID: 10809
		string GetName(TKey key);
	}
}
