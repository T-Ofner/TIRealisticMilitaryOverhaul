using System;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000F7 RID: 247
	public class PrefabProviderResource : IPrefabProvider
	{
		// Token: 0x060005E2 RID: 1506 RVA: 0x0000F4DA File Offset: 0x0000D6DA
		public PrefabProviderResource(string resourcePath)
		{
			this._resourcePath = resourcePath;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0000F4E9 File Offset: 0x0000D6E9
		public global::UnityEngine.Object GetPrefab()
		{
			GameObject gameObject = (GameObject)Resources.Load(this._resourcePath);
			Assert.That(gameObject != null, "Expected to find prefab at resource path '{0}'", this._resourcePath);
			return gameObject;
		}

		// Token: 0x04000112 RID: 274
		private readonly string _resourcePath;
	}
}
