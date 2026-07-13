using System;
using System.Collections.Generic;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000F4 RID: 244
	public class PrefabInstantiatorCached : IPrefabInstantiator
	{
		// Token: 0x060005D9 RID: 1497 RVA: 0x0000F464 File Offset: 0x0000D664
		public PrefabInstantiatorCached(IPrefabInstantiator subInstantiator)
		{
			this._subInstantiator = subInstantiator;
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x0000F473 File Offset: 0x0000D673
		public List<TypeValuePair> ExtraArguments
		{
			get
			{
				return this._subInstantiator.ExtraArguments;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x0000F480 File Offset: 0x0000D680
		public Type ArgumentTarget
		{
			get
			{
				return this._subInstantiator.ArgumentTarget;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0000F48D File Offset: 0x0000D68D
		public GameObjectCreationParameters GameObjectCreationParameters
		{
			get
			{
				return this._subInstantiator.GameObjectCreationParameters;
			}
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0000F49A File Offset: 0x0000D69A
		public global::UnityEngine.Object GetPrefab()
		{
			return this._subInstantiator.GetPrefab();
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0000F4A7 File Offset: 0x0000D6A7
		public IEnumerator<GameObject> Instantiate(List<TypeValuePair> args)
		{
			Assert.IsEmpty<TypeValuePair>(args);
			if (this._gameObject != null)
			{
				yield return this._gameObject;
				yield break;
			}
			IEnumerator<GameObject> runner = this._subInstantiator.Instantiate(new List<TypeValuePair>());
			bool hasMore = runner.MoveNext();
			this._gameObject = runner.Current;
			yield return this._gameObject;
			while (hasMore)
			{
				hasMore = runner.MoveNext();
			}
			yield break;
		}

		// Token: 0x0400010F RID: 271
		private readonly IPrefabInstantiator _subInstantiator;

		// Token: 0x04000110 RID: 272
		private GameObject _gameObject;
	}
}
