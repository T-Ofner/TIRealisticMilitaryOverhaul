using System;
using System.Collections.Generic;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000DC RID: 220
	public class EmptyGameObjectProvider : IProvider
	{
		// Token: 0x06000588 RID: 1416 RVA: 0x0000EE21 File Offset: 0x0000D021
		public EmptyGameObjectProvider(DiContainer container, GameObjectCreationParameters gameObjectBindInfo)
		{
			this._gameObjectBindInfo = gameObjectBindInfo;
			this._container = container;
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0000EE37 File Offset: 0x0000D037
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(GameObject);
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0000EE43 File Offset: 0x0000D043
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEmpty<TypeValuePair>(args);
			yield return new List<object> { this._container.CreateEmptyGameObject(this._gameObjectBindInfo, context) };
			yield break;
		}

		// Token: 0x040000E8 RID: 232
		private readonly DiContainer _container;

		// Token: 0x040000E9 RID: 233
		private readonly GameObjectCreationParameters _gameObjectBindInfo;
	}
}
