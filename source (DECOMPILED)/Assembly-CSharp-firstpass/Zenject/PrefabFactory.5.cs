using System;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200009E RID: 158
	public class PrefabFactory<P1, P2, P3, P4, T>
	{
		// Token: 0x06000381 RID: 897 RVA: 0x00009928 File Offset: 0x00007B28
		public virtual T Create(global::UnityEngine.Object prefab, P1 param, P2 param2, P3 param3, P4 param4)
		{
			Assert.That(prefab != null, "Null prefab given to factory create method when instantiating object with type '{0}'.", typeof(T));
			return (T)((object)this._container.InstantiatePrefabForComponentExplicit(typeof(T), prefab, InjectUtil.CreateArgListExplicit<P1, P2, P3, P4>(param, param2, param3, param4)));
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00009976 File Offset: 0x00007B76
		public virtual T Create(string prefabResourceName, P1 param, P2 param2, P3 param3, P4 param4)
		{
			Assert.That(!string.IsNullOrEmpty(prefabResourceName), "Null or empty prefab resource name given to factory create method when instantiating object with type '{0}'.", typeof(T));
			return this.Create((GameObject)Resources.Load(prefabResourceName), param, param2, param3, param4);
		}

		// Token: 0x04000079 RID: 121
		[Inject]
		protected readonly DiContainer _container;
	}
}
