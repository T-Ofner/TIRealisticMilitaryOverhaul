using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000074 RID: 116
	public class GameObjectFactory : IFactory<GameObject>, IFactory
	{
		// Token: 0x06000302 RID: 770 RVA: 0x00008CD2 File Offset: 0x00006ED2
		[Inject]
		public void Construct(global::UnityEngine.Object prefab, DiContainer container)
		{
			this._container = container;
			this._prefab = prefab;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00008CE2 File Offset: 0x00006EE2
		public GameObject Create()
		{
			return this._container.InstantiatePrefab(this._prefab);
		}

		// Token: 0x04000067 RID: 103
		private DiContainer _container;

		// Token: 0x04000068 RID: 104
		private global::UnityEngine.Object _prefab;
	}
}
