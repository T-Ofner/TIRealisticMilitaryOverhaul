using System;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200009A RID: 154
	public class PrefabFactory<T>
	{
		// Token: 0x06000375 RID: 885 RVA: 0x0000974C File Offset: 0x0000794C
		public T Create(global::UnityEngine.Object prefab)
		{
			Assert.That(prefab != null, "Null prefab given to factory create method when instantiating object with type '{0}'.", typeof(T));
			return this._container.InstantiatePrefabForComponent<T>(prefab);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00009775 File Offset: 0x00007975
		public virtual T Create(string prefabResourceName)
		{
			Assert.That(!string.IsNullOrEmpty(prefabResourceName), "Null or empty prefab resource name given to factory create method when instantiating object with type '{0}'.", typeof(T));
			return this.Create((GameObject)Resources.Load(prefabResourceName));
		}

		// Token: 0x04000075 RID: 117
		[Inject]
		protected readonly DiContainer _container;
	}
}
