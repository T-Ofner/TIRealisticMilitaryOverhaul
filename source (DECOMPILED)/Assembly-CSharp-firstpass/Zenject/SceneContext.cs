using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using ModestTree.Util;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using Zenject.Internal;

namespace Zenject
{
	// Token: 0x020000A9 RID: 169
	public class SceneContext : RunnableContext
	{
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x0000ABED File Offset: 0x00008DED
		public override DiContainer Container
		{
			get
			{
				return this._container;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x0000ABF5 File Offset: 0x00008DF5
		public bool IsValidating
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000ABF8 File Offset: 0x00008DF8
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x0000AC00 File Offset: 0x00008E00
		public IEnumerable<string> ContractNames
		{
			get
			{
				return this._contractNames;
			}
			set
			{
				this._contractNames.Clear();
				this._contractNames.AddRange(value);
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x0000AC1C File Offset: 0x00008E1C
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x0000AC55 File Offset: 0x00008E55
		public IEnumerable<string> ParentContractNames
		{
			get
			{
				List<string> list = new List<string>();
				if (!string.IsNullOrEmpty(this._parentContractName))
				{
					list.Add(this._parentContractName);
				}
				list.AddRange(this._parentContractNames);
				return list;
			}
			set
			{
				this._parentContractName = null;
				this._parentContractNames = value.ToList<string>();
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0000AC6A File Offset: 0x00008E6A
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x0000AC72 File Offset: 0x00008E72
		public bool ParentNewObjectsUnderRoot
		{
			get
			{
				return this._parentNewObjectsUnderRoot;
			}
			set
			{
				this._parentNewObjectsUnderRoot = value;
			}
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0000AC7B File Offset: 0x00008E7B
		private void CheckParentContractName()
		{
			if (!string.IsNullOrEmpty(this._parentContractName))
			{
				Debug.LogWarning("Field 'Parent Contract Name' is now deprecated! Please migrate to using the collection 'Parent Contract Names' instead on scene context '{0}'".Fmt(new object[] { base.name }));
			}
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000ACA8 File Offset: 0x00008EA8
		public void Awake()
		{
			this.CheckParentContractName();
			base.Initialize();
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000ACB6 File Offset: 0x00008EB6
		protected override void RunInternal()
		{
			ProjectContext.Instance.EnsureIsInitialized();
			Assert.That(!this.IsValidating);
			this.Install();
			this.Resolve();
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000ACDC File Offset: 0x00008EDC
		public override IEnumerable<GameObject> GetRootGameObjects()
		{
			return ZenUtilInternal.GetRootGameObjects(base.gameObject.scene);
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000ACF0 File Offset: 0x00008EF0
		private IEnumerable<DiContainer> GetParentContainers()
		{
			IEnumerable<string> parentContractNames = this.ParentContractNames;
			if (parentContractNames.IsEmpty<string>())
			{
				if (SceneContext.ParentContainers != null)
				{
					IEnumerable<DiContainer> parentContainers = SceneContext.ParentContainers;
					SceneContext.ParentContainers = null;
					return parentContainers;
				}
				return new DiContainer[] { ProjectContext.Instance.Container };
			}
			else
			{
				Assert.IsNull(SceneContext.ParentContainers, "Scene cannot have both a parent scene context name set and also an explicit parent container given");
				Func<string, bool> <>9__4;
				List<DiContainer> list = (from x in UnityUtil.AllLoadedScenes.Except(base.gameObject.scene).SelectMany<Scene, GameObject>((Scene scene) => scene.GetRootGameObjects()).SelectMany<GameObject, SceneContext>((GameObject root) => root.GetComponentsInChildren<SceneContext>())
						.Where<SceneContext>(delegate(SceneContext sceneContext)
						{
							IEnumerable<string> contractNames = sceneContext.ContractNames;
							Func<string, bool> func;
							if ((func = <>9__4) == null)
							{
								func = (<>9__4 = (string x) => parentContractNames.Contains(x));
							}
							return contractNames.Where<string>(func).Any<string>();
						})
					select x.Container).ToList<DiContainer>();
				if (!list.Any<DiContainer>())
				{
					throw Assert.CreateException("SceneContext on object {0} of scene {1} requires at least one of contracts '{2}', but none of the loaded SceneContexts implements that contract.", new object[]
					{
						base.gameObject.name,
						base.gameObject.scene.name,
						parentContractNames.Join(", ")
					});
				}
				return list;
			}
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000AE3C File Offset: 0x0000903C
		private List<SceneDecoratorContext> LookupDecoratorContexts()
		{
			if (this._contractNames.IsEmpty<string>())
			{
				return new List<SceneDecoratorContext>();
			}
			return (from decoratorContext in UnityUtil.AllLoadedScenes.Except(base.gameObject.scene).SelectMany<Scene, GameObject>((Scene scene) => scene.GetRootGameObjects()).SelectMany<GameObject, SceneDecoratorContext>((GameObject root) => root.GetComponentsInChildren<SceneDecoratorContext>())
				where this._contractNames.Contains(decoratorContext.DecoratedContractName)
				select decoratorContext).ToList<SceneDecoratorContext>();
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0000AED0 File Offset: 0x000090D0
		public void Install()
		{
			Assert.That(!this.IsValidating);
			Assert.That(!this._hasInstalled);
			this._hasInstalled = true;
			Assert.IsNull(this._container);
			IEnumerable<DiContainer> parents = this.GetParentContainers();
			Assert.That(!parents.IsEmpty<DiContainer>());
			Assert.That(parents.All<DiContainer>((DiContainer x) => x.IsValidating == parents.First<DiContainer>().IsValidating));
			this._container = new DiContainer(parents, parents.First<DiContainer>().IsValidating);
			Assert.That(this._decoratorContexts.IsEmpty<SceneDecoratorContext>());
			this._decoratorContexts.AddRange(this.LookupDecoratorContexts());
			if (this._parentNewObjectsUnderRoot)
			{
				this._container.DefaultParent = base.transform;
			}
			else
			{
				this._container.DefaultParent = null;
			}
			List<MonoBehaviour> list = new List<MonoBehaviour>();
			this.GetInjectableMonoBehaviours(list);
			foreach (MonoBehaviour monoBehaviour in list)
			{
				this._container.QueueForInject(monoBehaviour);
			}
			foreach (SceneDecoratorContext sceneDecoratorContext in this._decoratorContexts)
			{
				sceneDecoratorContext.Initialize(this._container);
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
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0000B07C File Offset: 0x0000927C
		public void Resolve()
		{
			Assert.That(this._hasInstalled);
			Assert.That(!this._hasResolved);
			this._hasResolved = true;
			this._container.ResolveDependencyRoots();
			this._container.FlushInjectQueue();
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000B0B4 File Offset: 0x000092B4
		private void InstallBindings(List<MonoBehaviour> injectableMonoBehaviours)
		{
			this._container.Bind(new Type[]
			{
				typeof(Context),
				typeof(SceneContext)
			}).To<SceneContext>().FromInstance(this);
			this._container.BindInterfacesTo<SceneContextRegistryAdderAndRemover>().AsSingle();
			this._container.BindExecutionOrder<SceneContextRegistryAdderAndRemover>(-1);
			foreach (SceneDecoratorContext sceneDecoratorContext in this._decoratorContexts)
			{
				sceneDecoratorContext.InstallDecoratorSceneBindings();
			}
			base.InstallSceneBindings(injectableMonoBehaviours);
			this._container.Bind(new Type[]
			{
				typeof(SceneKernel),
				typeof(MonoKernel)
			}).To<SceneKernel>().FromNewComponentOn(base.gameObject)
				.AsSingle()
				.NonLazy();
			this._container.Bind<ZenjectSceneLoader>().AsSingle();
			if (SceneContext.ExtraBindingsInstallMethod != null)
			{
				SceneContext.ExtraBindingsInstallMethod(this._container);
				SceneContext.ExtraBindingsInstallMethod = null;
			}
			foreach (SceneDecoratorContext sceneDecoratorContext2 in this._decoratorContexts)
			{
				sceneDecoratorContext2.InstallDecoratorInstallers();
			}
			base.InstallInstallers();
			foreach (SceneDecoratorContext sceneDecoratorContext3 in this._decoratorContexts)
			{
				sceneDecoratorContext3.InstallLateDecoratorInstallers();
			}
			if (SceneContext.ExtraBindingsLateInstallMethod != null)
			{
				SceneContext.ExtraBindingsLateInstallMethod(this._container);
				SceneContext.ExtraBindingsLateInstallMethod = null;
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000B274 File Offset: 0x00009474
		protected override void GetInjectableMonoBehaviours(List<MonoBehaviour> monoBehaviours)
		{
			ZenUtilInternal.GetInjectableMonoBehaviours(base.gameObject.scene, monoBehaviours);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000B287 File Offset: 0x00009487
		public static SceneContext Create()
		{
			return RunnableContext.CreateComponent<SceneContext>(new GameObject("SceneContext"));
		}

		// Token: 0x040000A1 RID: 161
		public static Action<DiContainer> ExtraBindingsInstallMethod;

		// Token: 0x040000A2 RID: 162
		public static Action<DiContainer> ExtraBindingsLateInstallMethod;

		// Token: 0x040000A3 RID: 163
		public static IEnumerable<DiContainer> ParentContainers;

		// Token: 0x040000A4 RID: 164
		[FormerlySerializedAs("ParentNewObjectsUnderRoot")]
		[Tooltip("When true, objects that are created at runtime will be parented to the SceneContext")]
		[SerializeField]
		private bool _parentNewObjectsUnderRoot;

		// Token: 0x040000A5 RID: 165
		[Tooltip("Optional contract names for this SceneContext, allowing contexts in subsequently loaded scenes to depend on it and be parented to it, and also for previously loaded decorators to be included")]
		[SerializeField]
		private List<string> _contractNames = new List<string>();

		// Token: 0x040000A6 RID: 166
		[Tooltip("Note: This field is deprecated!  It will be removed in future versions.")]
		[SerializeField]
		private string _parentContractName;

		// Token: 0x040000A7 RID: 167
		[Tooltip("Optional contract names of SceneContexts in previously loaded scenes that this context depends on and to which it should be parented")]
		[SerializeField]
		private List<string> _parentContractNames = new List<string>();

		// Token: 0x040000A8 RID: 168
		private DiContainer _container;

		// Token: 0x040000A9 RID: 169
		private readonly List<SceneDecoratorContext> _decoratorContexts = new List<SceneDecoratorContext>();

		// Token: 0x040000AA RID: 170
		private bool _hasInstalled;

		// Token: 0x040000AB RID: 171
		private bool _hasResolved;
	}
}
