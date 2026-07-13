using System;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000F6 RID: 246
	public class PrefabProvider : IPrefabProvider
	{
		// Token: 0x060005E0 RID: 1504 RVA: 0x0000F4BD File Offset: 0x0000D6BD
		public PrefabProvider(global::UnityEngine.Object prefab)
		{
			Assert.IsNotNull(prefab);
			this._prefab = prefab;
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0000F4D2 File Offset: 0x0000D6D2
		public global::UnityEngine.Object GetPrefab()
		{
			return this._prefab;
		}

		// Token: 0x04000111 RID: 273
		private readonly global::UnityEngine.Object _prefab;
	}
}
