using System;
using System.Linq;
using ModestTree;
using UnityEngine;
using Zenject.Internal;

namespace Zenject
{
	// Token: 0x0200012B RID: 299
	public class ProjectKernel : MonoKernel
	{
		// Token: 0x0600067A RID: 1658 RVA: 0x000116BA File Offset: 0x0000F8BA
		public void OnApplicationQuit()
		{
			this.ForceUnloadAllScenes(true);
			Assert.That(!base.IsDestroyed);
			global::UnityEngine.Object.DestroyImmediate(base.gameObject);
			Assert.That(base.IsDestroyed);
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x000116E8 File Offset: 0x0000F8E8
		public void ForceUnloadAllScenes(bool immediate = false)
		{
			Assert.That(!base.IsDestroyed);
			foreach (SceneContext sceneContext in ZenUtilInternal.GetAllSceneContexts().Reverse<SceneContext>().ToList<SceneContext>())
			{
				if (immediate)
				{
					global::UnityEngine.Object.DestroyImmediate(sceneContext.gameObject);
				}
				else
				{
					global::UnityEngine.Object.Destroy(sceneContext.gameObject);
				}
			}
		}
	}
}
