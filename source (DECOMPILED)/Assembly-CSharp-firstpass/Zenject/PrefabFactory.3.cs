using System;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200009C RID: 156
	public class PrefabFactory<P1, P2, T>
	{
		// Token: 0x0600037B RID: 891 RVA: 0x00009824 File Offset: 0x00007A24
		public virtual T Create(global::UnityEngine.Object prefab, P1 param, P2 param2)
		{
			Assert.That(prefab != null, "Null prefab given to factory create method when instantiating object with type '{0}'.", typeof(T));
			return (T)((object)this._container.InstantiatePrefabForComponentExplicit(typeof(T), prefab, InjectUtil.CreateArgListExplicit<P1, P2>(param, param2)));
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00009863 File Offset: 0x00007A63
		public virtual T Create(string prefabResourceName, P1 param, P2 param2)
		{
			Assert.That(!string.IsNullOrEmpty(prefabResourceName), "Null or empty prefab resource name given to factory create method when instantiating object with type '{0}'.", typeof(T));
			return this.Create((GameObject)Resources.Load(prefabResourceName), param, param2);
		}

		// Token: 0x04000077 RID: 119
		[Inject]
		protected readonly DiContainer _container;
	}
}
