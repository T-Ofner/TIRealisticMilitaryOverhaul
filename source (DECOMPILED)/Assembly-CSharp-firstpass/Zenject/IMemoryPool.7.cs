using System;

namespace Zenject
{
	// Token: 0x0200008A RID: 138
	public interface IMemoryPool<in TParam1, in TParam2, in TParam3, in TParam4, in TParam5, TValue> : IMemoryPool
	{
		// Token: 0x06000337 RID: 823
		TValue Spawn(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4, TParam5 param5);

		// Token: 0x06000338 RID: 824
		void Despawn(TValue item);
	}
}
