using System;

namespace Zenject
{
	// Token: 0x02000086 RID: 134
	public interface IMemoryPool<in TParam1, TValue> : IMemoryPool
	{
		// Token: 0x0600032F RID: 815
		TValue Spawn(TParam1 param);

		// Token: 0x06000330 RID: 816
		void Despawn(TValue item);
	}
}
