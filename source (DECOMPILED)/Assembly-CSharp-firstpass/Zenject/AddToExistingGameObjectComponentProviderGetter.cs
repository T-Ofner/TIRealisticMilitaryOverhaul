using System;
using System.Collections.Generic;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000D0 RID: 208
	public class AddToExistingGameObjectComponentProviderGetter : AddToGameObjectComponentProviderBase
	{
		// Token: 0x06000562 RID: 1378 RVA: 0x0000EB53 File Offset: 0x0000CD53
		public AddToExistingGameObjectComponentProviderGetter(Func<InjectContext, GameObject> gameObjectGetter, DiContainer container, Type componentType, object concreteIdentifier, List<TypeValuePair> extraArguments)
			: base(container, componentType, concreteIdentifier, extraArguments)
		{
			this._gameObjectGetter = gameObjectGetter;
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x0000EB68 File Offset: 0x0000CD68
		protected override bool ShouldToggleActive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0000EB6B File Offset: 0x0000CD6B
		protected override GameObject GetGameObject(InjectContext context)
		{
			GameObject gameObject = this._gameObjectGetter(context);
			Assert.IsNotNull(gameObject, "Provided Func<InjectContext, GameObject> returned null value for game object when using FromComponentOn");
			return gameObject;
		}

		// Token: 0x040000DB RID: 219
		private readonly Func<InjectContext, GameObject> _gameObjectGetter;
	}
}
