using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000D3 RID: 211
	public class GetFromPrefabComponentProvider : IProvider
	{
		// Token: 0x06000570 RID: 1392 RVA: 0x0000EC5D File Offset: 0x0000CE5D
		public GetFromPrefabComponentProvider(Type componentType, IPrefabInstantiator prefabInstantiator)
		{
			this._prefabInstantiator = prefabInstantiator;
			this._componentType = componentType;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0000EC73 File Offset: 0x0000CE73
		public Type GetInstanceType(InjectContext context)
		{
			return this._componentType;
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0000EC7B File Offset: 0x0000CE7B
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsNotNull(context);
			IEnumerator<GameObject> gameObjectRunner = this._prefabInstantiator.Instantiate(args);
			bool hasMore = gameObjectRunner.MoveNext();
			Component[] componentsInChildren = gameObjectRunner.Current.GetComponentsInChildren(this._componentType, true);
			Assert.That(componentsInChildren.Length >= 1, "Expected to find at least one component with type '{0}' on prefab '{1}'", this._componentType, this._prefabInstantiator.GetPrefab().name);
			yield return componentsInChildren.Cast<object>().ToList<object>();
			while (hasMore)
			{
				hasMore = gameObjectRunner.MoveNext();
			}
			yield break;
		}

		// Token: 0x040000E1 RID: 225
		private readonly IPrefabInstantiator _prefabInstantiator;

		// Token: 0x040000E2 RID: 226
		private readonly Type _componentType;
	}
}
