using System;

namespace Zenject
{
	// Token: 0x02000087 RID: 135
	public interface IMemoryPool<in TParam1, in TParam2, TValue> : IMemoryPool
	{
		// Token: 0x06000331 RID: 817
		TValue Spawn(TParam1 param1, TParam2 param2);

		// Token: 0x06000332 RID: 818
		void Despawn(TValue item);
	}
}
