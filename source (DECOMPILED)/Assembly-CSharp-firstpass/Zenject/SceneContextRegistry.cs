using System;
using System.Collections.Generic;
using ModestTree;
using UnityEngine.SceneManagement;

namespace Zenject
{
	// Token: 0x0200012D RID: 301
	public class SceneContextRegistry
	{
		// Token: 0x0600067E RID: 1662 RVA: 0x00011778 File Offset: 0x0000F978
		public void Add(SceneContext context)
		{
			Assert.That(!this._map.ContainsKey(context.gameObject.scene));
			this._map.Add(context.gameObject.scene, context);
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x000117AF File Offset: 0x0000F9AF
		public SceneContext GetSceneContextForScene(Scene scene)
		{
			return this._map[scene];
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x000117BD File Offset: 0x0000F9BD
		public void Remove(SceneContext context)
		{
			this._map.RemoveWithConfirm(context.gameObject.scene);
		}

		// Token: 0x04000199 RID: 409
		private readonly Dictionary<Scene, SceneContext> _map = new Dictionary<Scene, SceneContext>();
	}
}
