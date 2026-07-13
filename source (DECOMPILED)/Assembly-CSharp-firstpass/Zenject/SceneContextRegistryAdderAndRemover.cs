using System;

namespace Zenject
{
	// Token: 0x0200012E RID: 302
	public class SceneContextRegistryAdderAndRemover : IInitializable, IDisposable
	{
		// Token: 0x06000682 RID: 1666 RVA: 0x000117E8 File Offset: 0x0000F9E8
		public SceneContextRegistryAdderAndRemover(SceneContext sceneContext, SceneContextRegistry registry)
		{
			this._registry = registry;
			this._sceneContext = sceneContext;
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x000117FE File Offset: 0x0000F9FE
		public void Initialize()
		{
			this._registry.Add(this._sceneContext);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00011811 File Offset: 0x0000FA11
		public void Dispose()
		{
			this._registry.Remove(this._sceneContext);
		}

		// Token: 0x0400019A RID: 410
		private readonly SceneContextRegistry _registry;

		// Token: 0x0400019B RID: 411
		private readonly SceneContext _sceneContext;
	}
}
