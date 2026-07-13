using System;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200009D RID: 157
	public class PrefabFactory<P1, P2, P3, T>
	{
		// Token: 0x0600037E RID: 894 RVA: 0x000098A0 File Offset: 0x00007AA0
		public virtual T Create(global::UnityEngine.Object prefab, P1 param, P2 param2, P3 param3)
		{
			Assert.That(prefab != null, "Null prefab given to factory create method when instantiating object with type '{0}'.", typeof(T));
			return (T)((object)this._container.InstantiatePrefabForComponentExplicit(typeof(T), prefab, InjectUtil.CreateArgListExplicit<P1, P2, P3>(param, param2, param3)));
		}

		// Token: 0x0600037F RID: 895 RVA: 0x000098EC File Offset: 0x00007AEC
		public virtual T Create(string prefabResourceName, P1 param, P2 param2, P3 param3)
		{
			Assert.That(!string.IsNullOrEmpty(prefabResourceName), "Null or empty prefab resource name given to factory create method when instantiating object with type '{0}'.", typeof(T));
			return this.Create((GameObject)Resources.Load(prefabResourceName), param, param2, param3);
		}

		// Token: 0x04000078 RID: 120
		[Inject]
		protected readonly DiContainer _container;
	}
}
