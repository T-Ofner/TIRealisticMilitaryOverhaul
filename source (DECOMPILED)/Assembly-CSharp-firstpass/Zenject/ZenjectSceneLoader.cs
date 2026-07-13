using System;
using ModestTree;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Zenject
{
	// Token: 0x02000177 RID: 375
	public class ZenjectSceneLoader
	{
		// Token: 0x06000798 RID: 1944 RVA: 0x0001461E File Offset: 0x0001281E
		public ZenjectSceneLoader(SceneContext sceneRoot, ProjectKernel projectKernel)
		{
			this._projectKernel = projectKernel;
			this._sceneContainer = sceneRoot.Container;
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00014639 File Offset: 0x00012839
		public void LoadScene(string sceneName)
		{
			this.LoadScene(sceneName, LoadSceneMode.Single);
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00014643 File Offset: 0x00012843
		public void LoadScene(string sceneName, LoadSceneMode loadMode)
		{
			this.LoadScene(sceneName, loadMode, null);
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x0001464E File Offset: 0x0001284E
		public void LoadScene(string sceneName, LoadSceneMode loadMode, Action<DiContainer> extraBindings)
		{
			this.LoadScene(sceneName, loadMode, extraBindings, LoadSceneRelationship.None);
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x0001465A File Offset: 0x0001285A
		public void LoadScene(string sceneName, LoadSceneMode loadMode, Action<DiContainer> extraBindings, LoadSceneRelationship containerMode)
		{
			this.LoadScene(sceneName, loadMode, extraBindings, containerMode, null);
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00014668 File Offset: 0x00012868
		public void LoadScene(string sceneName, LoadSceneMode loadMode, Action<DiContainer> extraBindings, LoadSceneRelationship containerMode, Action<DiContainer> extraBindingsLate)
		{
			this.PrepareForLoadScene(loadMode, extraBindings, extraBindingsLate, containerMode);
			Assert.That(Application.CanStreamedLevelBeLoaded(sceneName), "Unable to load scene '{0}'", sceneName);
			SceneManager.LoadScene(sceneName, loadMode);
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x0001468E File Offset: 0x0001288E
		public AsyncOperation LoadSceneAsync(string sceneName)
		{
			return this.LoadSceneAsync(sceneName, LoadSceneMode.Single);
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00014698 File Offset: 0x00012898
		public AsyncOperation LoadSceneAsync(string sceneName, LoadSceneMode loadMode)
		{
			return this.LoadSceneAsync(sceneName, loadMode, null);
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x000146A3 File Offset: 0x000128A3
		public AsyncOperation LoadSceneAsync(string sceneName, LoadSceneMode loadMode, Action<DiContainer> extraBindings)
		{
			return this.LoadSceneAsync(sceneName, loadMode, extraBindings, LoadSceneRelationship.None);
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x000146AF File Offset: 0x000128AF
		public AsyncOperation LoadSceneAsync(string sceneName, LoadSceneMode loadMode, Action<DiContainer> extraBindings, LoadSceneRelationship containerMode)
		{
			return this.LoadSceneAsync(sceneName, loadMode, extraBindings, containerMode, null);
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x000146BD File Offset: 0x000128BD
		public AsyncOperation LoadSceneAsync(string sceneName, LoadSceneMode loadMode, Action<DiContainer> extraBindings, LoadSceneRelationship containerMode, Action<DiContainer> extraBindingsLate)
		{
			this.PrepareForLoadScene(loadMode, extraBindings, extraBindingsLate, containerMode);
			Assert.That(Application.CanStreamedLevelBeLoaded(sceneName), "Unable to load scene '{0}'", sceneName);
			return SceneManager.LoadSceneAsync(sceneName, loadMode);
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x000146E4 File Offset: 0x000128E4
		private void PrepareForLoadScene(LoadSceneMode loadMode, Action<DiContainer> extraBindings, Action<DiContainer> extraBindingsLate, LoadSceneRelationship containerMode)
		{
			if (loadMode == LoadSceneMode.Single)
			{
				Assert.IsEqual(containerMode, LoadSceneRelationship.None);
				this._projectKernel.ForceUnloadAllScenes(false);
			}
			if (containerMode == LoadSceneRelationship.None)
			{
				SceneContext.ParentContainers = null;
			}
			else if (containerMode == LoadSceneRelationship.Child)
			{
				SceneContext.ParentContainers = new DiContainer[] { this._sceneContainer };
			}
			else
			{
				Assert.IsEqual(containerMode, LoadSceneRelationship.Sibling);
				SceneContext.ParentContainers = this._sceneContainer.ParentContainers;
			}
			SceneContext.ExtraBindingsInstallMethod = extraBindings;
			SceneContext.ExtraBindingsLateInstallMethod = extraBindingsLate;
		}

		// Token: 0x040001F3 RID: 499
		private readonly ProjectKernel _projectKernel;

		// Token: 0x040001F4 RID: 500
		private readonly DiContainer _sceneContainer;
	}
}
