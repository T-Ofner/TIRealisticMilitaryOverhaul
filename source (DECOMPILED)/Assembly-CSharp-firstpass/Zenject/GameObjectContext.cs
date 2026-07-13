using System;
using System.Collections.Generic;
using ModestTree;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject.Internal;

namespace Zenject
{
	// Token: 0x020000A6 RID: 166
	public class GameObjectContext : RunnableContext
	{
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060003CB RID: 971 RVA: 0x0000A5B2 File Offset: 0x000087B2
		public override DiContainer Container
		{
			get
			{
				return this._container;
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0000A5BA File Offset: 0x000087BA
		public override IEnumerable<GameObject> GetRootGameObjects()
		{
			return new GameObject[] { base.gameObject };
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0000A5CB File Offset: 0x000087CB
		[Inject]
		public void Construct(DiContainer parentContainer)
		{
			Assert.IsNull(this._container);
			this._container = parentContainer.CreateSubContainer();
			base.Initialize();
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0000A5EC File Offset: 0x000087EC
		protected override void RunInternal()
		{
			List<MonoBehaviour> list = new List<MonoBehaviour>();
			this.GetInjectableMonoBehaviours(list);
			foreach (MonoBehaviour monoBehaviour in list)
			{
				if (monoBehaviour is MonoKernel)
				{
					Assert.That(monoBehaviour == this._kernel, "Found MonoKernel derived class that is not hooked up to GameObjectContext.  If you use MonoKernel, you must indicate this to GameObjectContext by dragging and dropping it to the Kernel field in the inspector");
				}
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
			if (this._container.IsValidating)
			{
				this._container.ValidateValidatables();
			}
			if (base.gameObject.scene.isLoaded && !this._container.IsValidating)
			{
				this._kernel = this._container.Resolve<MonoKernel>();
				this._kernel.Initialize();
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0000A704 File Offset: 0x00008904
		protected override void GetInjectableMonoBehaviours(List<MonoBehaviour> monoBehaviours)
		{
			foreach (MonoBehaviour monoBehaviour in base.GetComponents<MonoBehaviour>())
			{
				if (!(monoBehaviour == null) && ZenUtilInternal.IsInjectableMonoBehaviourType(monoBehaviour.GetType()) && !(monoBehaviour == this))
				{
					monoBehaviours.Add(monoBehaviour);
				}
			}
			for (int j = 0; j < base.transform.childCount; j++)
			{
				Transform child = base.transform.GetChild(j);
				if (child != null)
				{
					ZenUtilInternal.GetInjectableMonoBehaviours(child.gameObject, monoBehaviours);
				}
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0000A78C File Offset: 0x0000898C
		private void InstallBindings(List<MonoBehaviour> injectableMonoBehaviours)
		{
			this._container.DefaultParent = base.transform;
			this._container.Bind<Context>().FromInstance(this);
			this._container.Bind<GameObjectContext>().FromInstance(this);
			if (this._kernel == null)
			{
				this._container.Bind<MonoKernel>().To<DefaultGameObjectKernel>().FromNewComponentOn(base.gameObject)
					.AsSingle()
					.NonLazy();
			}
			else
			{
				this._container.Bind<MonoKernel>().FromInstance(this._kernel).AsSingle()
					.NonLazy();
			}
			base.InstallSceneBindings(injectableMonoBehaviours);
			base.InstallInstallers();
		}

		// Token: 0x04000098 RID: 152
		[SerializeField]
		[Tooltip("Note that this field is optional and can be ignored in most cases.  This is really only needed if you want to control the 'Script Execution Order' of your subcontainer.  In this case, define a new class that derives from MonoKernel, add it to this game object, then drag it into this field.  Then you can set a value for 'Script Execution Order' for this new class and this will control when all ITickable/IInitializable classes bound within this subcontainer get called.")]
		[FormerlySerializedAs("_facade")]
		private MonoKernel _kernel;

		// Token: 0x04000099 RID: 153
		private DiContainer _container;
	}
}
