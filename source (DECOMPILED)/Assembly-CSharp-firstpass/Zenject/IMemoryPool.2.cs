using System;

namespace Zenject
{
	// Token: 0x02000085 RID: 133
	public interface IMemoryPool<TValue> : IMemoryPool
	{
		// Token: 0x0600032D RID: 813
		TValue Spawn();

		// Token: 0x0600032E RID: 814
		void Despawn(TValue item);
	}
}
