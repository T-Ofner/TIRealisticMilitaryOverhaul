using System;

namespace Zenject
{
	// Token: 0x02000088 RID: 136
	public interface IMemoryPool<in TParam1, in TParam2, in TParam3, TValue> : IMemoryPool
	{
		// Token: 0x06000333 RID: 819
		TValue Spawn(TParam1 param1, TParam2 param2, TParam3 param3);

		// Token: 0x06000334 RID: 820
		void Despawn(TValue item);
	}
}
