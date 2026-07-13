using System;
using System.Collections.Generic;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000111 RID: 273
	public class SubContainerCreatorByNewPrefab : ISubContainerCreator
	{
		// Token: 0x0600062C RID: 1580 RVA: 0x00010499 File Offset: 0x0000E699
		public SubContainerCreatorByNewPrefab(DiContainer container, IPrefabProvider prefabProvider, GameObjectCreationParameters gameObjectBindInfo)
		{
			this._gameObjectBindInfo = gameObjectBindInfo;
			this._prefabProvider = prefabProvider;
			this._container = container;
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x000104B8 File Offset: 0x0000E6B8
		public DiContainer CreateSubContainer(List<TypeValuePair> args, InjectContext parentContext)
		{
			Assert.That(args.IsEmpty<TypeValuePair>());
			global::UnityEngine.Object prefab = this._prefabProvider.GetPrefab();
			GameObjectContext component = this._container.InstantiatePrefab(prefab, this._gameObjectBindInfo).GetComponent<GameObjectContext>();
			Assert.That(component != null, "Expected prefab with name '{0}' to container a component of type 'GameObjectContext'", prefab.name);
			return component.Container;
		}

		// Token: 0x04000165 RID: 357
		private readonly GameObjectCreationParameters _gameObjectBindInfo;

		// Token: 0x04000166 RID: 358
		private readonly IPrefabProvider _prefabProvider;

		// Token: 0x04000167 RID: 359
		private readonly DiContainer _container;
	}
}
