using System;

namespace Zenject
{
	// Token: 0x02000089 RID: 137
	public interface IMemoryPool<in TParam1, in TParam2, in TParam3, in TParam4, TValue> : IMemoryPool
	{
		// Token: 0x06000335 RID: 821
		TValue Spawn(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4);

		// Token: 0x06000336 RID: 822
		void Despawn(TValue item);
	}
}
