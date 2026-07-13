using System;
using System.Collections.Generic;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000D4 RID: 212
	public class InstantiateOnPrefabComponentProvider : IProvider
	{
		// Token: 0x06000573 RID: 1395 RVA: 0x0000EC98 File Offset: 0x0000CE98
		public InstantiateOnPrefabComponentProvider(Type componentType, IPrefabInstantiator prefabInstantiator)
		{
			this._prefabInstantiator = prefabInstantiator;
			this._componentType = componentType;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0000ECAE File Offset: 0x0000CEAE
		public Type GetInstanceType(InjectContext context)
		{
			return this._componentType;
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0000ECB6 File Offset: 0x0000CEB6
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsNotNull(context);
			IEnumerator<GameObject> gameObjectRunner = this._prefabInstantiator.Instantiate(args);
			bool hasMore = gameObjectRunner.MoveNext();
			Component component = gameObjectRunner.Current.AddComponent(this._componentType);
			yield return new List<object> { component };
			while (hasMore)
			{
				hasMore = gameObjectRunner.MoveNext();
			}
			yield break;
		}

		// Token: 0x040000E3 RID: 227
		private readonly IPrefabInstantiator _prefabInstantiator;

		// Token: 0x040000E4 RID: 228
		private readonly Type _componentType;
	}
}
