using System;
using System.Collections.Generic;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000D2 RID: 210
	public class AddToNewGameObjectComponentProvider : AddToGameObjectComponentProviderBase
	{
		// Token: 0x0600056D RID: 1389 RVA: 0x0000EBF1 File Offset: 0x0000CDF1
		public AddToNewGameObjectComponentProvider(DiContainer container, Type componentType, object concreteIdentifier, List<TypeValuePair> extraArguments, GameObjectCreationParameters gameObjectBindInfo)
			: base(container, componentType, concreteIdentifier, extraArguments)
		{
			this._gameObjectBindInfo = gameObjectBindInfo;
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x0000EC06 File Offset: 0x0000CE06
		protected override bool ShouldToggleActive
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0000EC0C File Offset: 0x0000CE0C
		protected override GameObject GetGameObject(InjectContext context)
		{
			if (this._gameObjectBindInfo.Name == null)
			{
				this._gameObjectBindInfo.Name = (base.ConcreteIdentifier as string) ?? base.ComponentType.Name;
			}
			return base.Container.CreateEmptyGameObject(this._gameObjectBindInfo, context);
		}

		// Token: 0x040000E0 RID: 224
		private readonly GameObjectCreationParameters _gameObjectBindInfo;
	}
}
