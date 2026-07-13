using System;
using System.Collections.Generic;
using ModestTree;
using UnityEngine;
using Zenject.Internal;

namespace Zenject
{
	// Token: 0x020000A7 RID: 167
	public class ProjectContext : Context
	{
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x0000A838 File Offset: 0x00008A38
		public override DiContainer Container
		{
			get
			{
				return this._container;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x0000A840 File Offset: 0x00008A40
		public static bool HasInstance
		{
			get
			{
				return ProjectContext._instance != null;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x0000A84D File Offset: 0x00008A4D
		public static ProjectContext Instance
		{
			get
			{
				if (ProjectContext._instance == null)
				{
					ProjectContext.InstantiateAndInitialize();
					Assert.IsNotNull(ProjectContext._instance);
				}
				return ProjectContext._instance;
			}
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0000A870 File Offset: 0x00008A70
		public override IEnumerable<GameObject> GetRootGameObjects()
		{
			return new GameObject[] { base.gameObject };
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0000A884 File Offset: 0x00008A84
		public static GameObject TryGetPrefab()
		{
			GameObject gameObject = (GameObject)Resources.Load("ProjectContext");
			if (gameObject == null)
			{
				gameObject = (GameObject)Resources.Load("ProjectCompositionRoot");
			}
			return gameObject;
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0000A8BC File Offset: 0x00008ABC
		private static void InstantiateAndInitialize()
		{
			Assert.That(global::UnityEngine.Object.FindObjectsOfType<ProjectContext>().IsEmpty<ProjectContext>(), "Tried to create multiple instances of ProjectContext!");
			GameObject gameObject = ProjectContext.TryGetPrefab();
			bool flag = false;
			if (gameObject == null)
			{
				ProjectContext._instance = new GameObject("ProjectContext").AddComponent<ProjectContext>();
			}
			else
			{
				bool activeSelf = gameObject.activeSelf;
				flag = activeSelf;
				if (activeSelf)
				{
					gameObject.SetActive(false);
				}
				try
				{
					ProjectContext._instance = global::UnityEngine.Object.Instantiate<GameObject>(gameObject).GetComponent<ProjectContext>();
				}
				finally
				{
					if (activeSelf)
					{
						gameObject.SetActive(true);
					}
				}
				Assert.IsNotNull(ProjectContext._instance, "Could not find ProjectContext component on prefab 'Resources/{0}.prefab'", "ProjectContext");
			}
			ProjectContext._instance.Initialize();
			if (flag)
			{
				ProjectContext._instance.gameObject.SetActive(true);
			}
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0000A978 File Offset: 0x00008B78
		public void EnsureIsInitialized()
		{
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0000A97A File Offset: 0x00008B7A
		public void Awake()
		{
			if (Application.isPlaying)
			{
				global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0000A990 File Offset: 0x00008B90
		private void Initialize()
		{
			Assert.IsNull(this._container);
			bool flag = false;
			this._container = new DiContainer(new DiContainer[] { StaticContext.Container }, flag);
			List<MonoBehaviour> list = new List<MonoBehaviour>();
			this.GetInjectableMonoBehaviours(list);
			foreach (MonoBehaviour monoBehaviour in list)
			{
				this._container.QueueForInject(monoBehaviour);
			}
			this._container.IsInstalling = true;
			try
			{
				this.InstallBindings(list);
			}
			finally
			{
				this._container.IsInstalling = false;
			}
			this._container.ResolveDependencyRoots();
			this._container.FlushInjectQueue();
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0000AA5C File Offset: 0x00008C5C
		protected override void GetInjectableMonoBehaviours(List<MonoBehaviour> monoBehaviours)
		{
			ZenUtilInternal.GetInjectableMonoBehaviours(base.gameObject, monoBehaviours);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0000AA6C File Offset: 0x00008C6C
		private void InstallBindings(List<MonoBehaviour> injectableMonoBehaviours)
		{
			this._container.DefaultParent = base.transform;
			this._container.Bind(new Type[]
			{
				typeof(TickableManager),
				typeof(InitializableManager),
				typeof(DisposableManager),
				typeof(GuiRenderableManager)
			}).ToSelf().AsSingle()
				.CopyIntoAllSubContainers();
			this._container.Bind<SignalManager>().AsSingle();
			this._container.Bind<Context>().FromInstance(this);
			this._container.Bind(new Type[]
			{
				typeof(ProjectKernel),
				typeof(MonoKernel)
			}).To<ProjectKernel>().FromNewComponentOn(base.gameObject)
				.AsSingle()
				.NonLazy();
			this._container.Bind<SceneContextRegistry>().AsSingle();
			base.InstallSceneBindings(injectableMonoBehaviours);
			base.InstallInstallers();
		}

		// Token: 0x0400009A RID: 154
		public const string ProjectContextResourcePath = "ProjectContext";

		// Token: 0x0400009B RID: 155
		public const string ProjectContextResourcePathOld = "ProjectCompositionRoot";

		// Token: 0x0400009C RID: 156
		private static ProjectContext _instance;

		// Token: 0x0400009D RID: 157
		private DiContainer _container;
	}
}
