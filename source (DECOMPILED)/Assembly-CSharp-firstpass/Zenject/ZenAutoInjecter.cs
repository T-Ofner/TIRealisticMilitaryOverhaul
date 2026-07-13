using System;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000174 RID: 372
	public class ZenAutoInjecter : MonoBehaviour
	{
		// Token: 0x06000792 RID: 1938 RVA: 0x00014578 File Offset: 0x00012778
		[Inject]
		public void Construct()
		{
			if (!this._hasStarted)
			{
				throw Assert.CreateException("ZenAutoInjecter was injected!  Do not use ZenAutoInjecter for objects that are instantiated through zenject or which exist in the initial scene hierarchy");
			}
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0001458D File Offset: 0x0001278D
		public void Start()
		{
			this._hasStarted = true;
			this.LookupContainer().InjectGameObject(base.gameObject);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x000145A8 File Offset: 0x000127A8
		private DiContainer LookupContainer()
		{
			if (this._containerSource == ZenAutoInjecter.ContainerSources.ProjectContext)
			{
				return ProjectContext.Instance.Container;
			}
			Assert.IsEqual(this._containerSource, ZenAutoInjecter.ContainerSources.SceneContext);
			return ProjectContext.Instance.Container.Resolve<SceneContextRegistry>().GetSceneContextForScene(base.gameObject.scene).Container;
		}

		// Token: 0x040001ED RID: 493
		[SerializeField]
		private ZenAutoInjecter.ContainerSources _containerSource;

		// Token: 0x040001EE RID: 494
		private bool _hasStarted;

		// Token: 0x02000295 RID: 661
		public enum ContainerSources
		{
			// Token: 0x04000559 RID: 1369
			SceneContext,
			// Token: 0x0400055A RID: 1370
			ProjectContext
		}
	}
}
