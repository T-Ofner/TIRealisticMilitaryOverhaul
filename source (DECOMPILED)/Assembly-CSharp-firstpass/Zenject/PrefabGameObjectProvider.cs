using System;
using System.Collections.Generic;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000DD RID: 221
	public class PrefabGameObjectProvider : IProvider
	{
		// Token: 0x0600058B RID: 1419 RVA: 0x0000EE60 File Offset: 0x0000D060
		public PrefabGameObjectProvider(IPrefabInstantiator prefabCreator)
		{
			this._prefabCreator = prefabCreator;
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x0000EE6F File Offset: 0x0000D06F
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(GameObject);
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0000EE7B File Offset: 0x0000D07B
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			IEnumerator<GameObject> runner = this._prefabCreator.Instantiate(args);
			bool hasMore = runner.MoveNext();
			GameObject gameObject = runner.Current;
			yield return new List<object> { gameObject };
			while (hasMore)
			{
				hasMore = runner.MoveNext();
			}
			yield break;
		}

		// Token: 0x040000EA RID: 234
		private readonly IPrefabInstantiator _prefabCreator;
	}
}
