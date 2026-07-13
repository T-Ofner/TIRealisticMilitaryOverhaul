using System;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200009B RID: 155
	public class PrefabFactory<P1, T>
	{
		// Token: 0x06000378 RID: 888 RVA: 0x000097AD File Offset: 0x000079AD
		public virtual T Create(global::UnityEngine.Object prefab, P1 param)
		{
			Assert.That(prefab != null, "Null prefab given to factory create method when instantiating object with type '{0}'.", typeof(T));
			return (T)((object)this._container.InstantiatePrefabForComponentExplicit(typeof(T), prefab, InjectUtil.CreateArgListExplicit<P1>(param)));
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000097EB File Offset: 0x000079EB
		public virtual T Create(string prefabResourceName, P1 param)
		{
			Assert.That(!string.IsNullOrEmpty(prefabResourceName), "Null or empty prefab resource name given to factory create method when instantiating object with type '{0}'.", typeof(T));
			return this.Create((GameObject)Resources.Load(prefabResourceName), param);
		}

		// Token: 0x04000076 RID: 118
		[Inject]
		protected readonly DiContainer _container;
	}
}
