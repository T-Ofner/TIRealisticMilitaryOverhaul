using System;
using System.Collections.Generic;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000112 RID: 274
	public abstract class SubContainerCreatorByNewPrefabDynamicContext : ISubContainerCreator
	{
		// Token: 0x0600062E RID: 1582 RVA: 0x0001050F File Offset: 0x0000E70F
		public SubContainerCreatorByNewPrefabDynamicContext(DiContainer container, IPrefabProvider prefabProvider, GameObjectCreationParameters gameObjectBindInfo)
		{
			this._gameObjectBindInfo = gameObjectBindInfo;
			this._prefabProvider = prefabProvider;
			this._container = container;
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0001052C File Offset: 0x0000E72C
		public DiContainer CreateSubContainer(List<TypeValuePair> args, InjectContext parentContext)
		{
			global::UnityEngine.Object prefab = this._prefabProvider.GetPrefab();
			bool flag;
			GameObject gameObject = this._container.CreateAndParentPrefab(prefab, this._gameObjectBindInfo, null, out flag);
			if (gameObject.GetComponent<GameObjectContext>() != null)
			{
				throw Assert.CreateException("Found GameObjectContext already attached to prefab with name '{0}'!  When using ByNewPrefabMethod, the GameObjectContext is added to the prefab dynamically", new object[] { prefab.name });
			}
			GameObjectContext gameObjectContext = gameObject.AddComponent<GameObjectContext>();
			this.AddInstallers(args, gameObjectContext);
			this._container.Inject(gameObjectContext);
			if (flag)
			{
				gameObject.SetActive(true);
			}
			return gameObjectContext.Container;
		}

		// Token: 0x06000630 RID: 1584
		protected abstract void AddInstallers(List<TypeValuePair> args, GameObjectContext context);

		// Token: 0x04000168 RID: 360
		private readonly GameObjectCreationParameters _gameObjectBindInfo;

		// Token: 0x04000169 RID: 361
		private readonly IPrefabProvider _prefabProvider;

		// Token: 0x0400016A RID: 362
		private readonly DiContainer _container;
	}
}
