using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000F3 RID: 243
	public class PrefabInstantiator : IPrefabInstantiator
	{
		// Token: 0x060005D3 RID: 1491 RVA: 0x0000F3FC File Offset: 0x0000D5FC
		public PrefabInstantiator(DiContainer container, GameObjectCreationParameters gameObjectBindInfo, Type argumentTarget, List<TypeValuePair> extraArguments, IPrefabProvider prefabProvider)
		{
			this._prefabProvider = prefabProvider;
			this._extraArguments = extraArguments;
			this._container = container;
			this._gameObjectBindInfo = gameObjectBindInfo;
			this._argumentTarget = argumentTarget;
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x0000F429 File Offset: 0x0000D629
		public GameObjectCreationParameters GameObjectCreationParameters
		{
			get
			{
				return this._gameObjectBindInfo;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0000F431 File Offset: 0x0000D631
		public Type ArgumentTarget
		{
			get
			{
				return this._argumentTarget;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x0000F439 File Offset: 0x0000D639
		public List<TypeValuePair> ExtraArguments
		{
			get
			{
				return this._extraArguments;
			}
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0000F441 File Offset: 0x0000D641
		public global::UnityEngine.Object GetPrefab()
		{
			return this._prefabProvider.GetPrefab();
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x0000F44E File Offset: 0x0000D64E
		public IEnumerator<GameObject> Instantiate(List<TypeValuePair> args)
		{
			InjectContext context = new InjectContext(this._container, this._argumentTarget, null);
			bool shouldMakeActive;
			GameObject gameObject = this._container.CreateAndParentPrefab(this.GetPrefab(), this._gameObjectBindInfo, context, out shouldMakeActive);
			Assert.IsNotNull(gameObject);
			yield return gameObject;
			List<TypeValuePair> list = this._extraArguments.Concat<TypeValuePair>(args).ToList<TypeValuePair>();
			if (this._argumentTarget == null)
			{
				Assert.That(list.IsEmpty<TypeValuePair>(), "Unexpected arguments provided to prefab instantiator.  Arguments are not allowed if binding multiple components in the same binding");
			}
			if (this._argumentTarget == null || list.IsEmpty<TypeValuePair>())
			{
				this._container.InjectGameObject(gameObject);
			}
			else
			{
				InjectArgs injectArgs = new InjectArgs
				{
					ExtraArgs = list,
					Context = context,
					ConcreteIdentifier = null
				};
				this._container.InjectGameObjectForComponentExplicit(gameObject, this._argumentTarget, injectArgs);
			}
			if (shouldMakeActive)
			{
				gameObject.SetActive(true);
			}
			yield break;
		}

		// Token: 0x0400010A RID: 266
		private readonly IPrefabProvider _prefabProvider;

		// Token: 0x0400010B RID: 267
		private readonly DiContainer _container;

		// Token: 0x0400010C RID: 268
		private readonly List<TypeValuePair> _extraArguments;

		// Token: 0x0400010D RID: 269
		private readonly GameObjectCreationParameters _gameObjectBindInfo;

		// Token: 0x0400010E RID: 270
		private readonly Type _argumentTarget;
	}
}
