using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000170 RID: 368
	public class PoolCleanupChecker : ILateDisposable
	{
		// Token: 0x06000779 RID: 1913 RVA: 0x00013F10 File Offset: 0x00012110
		public PoolCleanupChecker([Inject(Optional = true, Source = InjectSources.Local)] List<IMemoryPool> poolFactories)
		{
			this._poolFactories = poolFactories;
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00013F20 File Offset: 0x00012120
		public void LateDispose()
		{
			foreach (IMemoryPool memoryPool in this._poolFactories)
			{
				Assert.IsEqual(memoryPool.NumActive, 0, "Found active objects in pool '{0}' during dispose.  Did you forget to despawn an object of type '{1}'?".Fmt(new object[]
				{
					memoryPool.GetType(),
					memoryPool.ItemType
				}));
			}
		}

		// Token: 0x040001EA RID: 490
		private readonly List<IMemoryPool> _poolFactories;
	}
}
