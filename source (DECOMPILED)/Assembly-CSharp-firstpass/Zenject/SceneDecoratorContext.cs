using System;
using System.Collections.Generic;
using ModestTree;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject.Internal;

namespace Zenject
{
	// Token: 0x020000AA RID: 170
	public class SceneDecoratorContext : Context
	{
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x0000B2D4 File Offset: 0x000094D4
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x0000B2DC File Offset: 0x000094DC
		public IEnumerable<MonoInstaller> LateInstallers
		{
			get
			{
				return this._lateInstallers;
			}
			set
			{
				this._lateInstallers.Clear();
				this._lateInstallers.AddRange(value);
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x0000B2F5 File Offset: 0x000094F5
		// (set) Token: 0x060003FE RID: 1022 RVA: 0x0000B2FD File Offset: 0x000094FD
		public IEnumerable<MonoInstaller> LateInstallerPrefabs
		{
			get
			{
				return this._lateInstallerPrefabs;
			}
			set
			{
				this._lateInstallerPrefabs.Clear();
				this._lateInstallerPrefabs.AddRange(value);
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x0000B316 File Offset: 0x00009516
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x0000B31E File Offset: 0x0000951E
		public IEnumerable<ScriptableObjectInstaller> LateScriptableObjectInstallers
		{
			get
			{
				return this._lateScriptableObjectInstallers;
			}
			set
			{
				this._lateScriptableObjectInstallers.Clear();
				this._lateScriptableObjectInstallers.AddRange(value);
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x0000B337 File Offset: 0x00009537
		public string DecoratedContractName
		{
			get
			{
				return this._decoratedContractName;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x0000B33F File Offset: 0x0000953F
		public override DiContainer Container
		{
			get
			{
				Assert.IsNotNull(this._container);
				return this._container;
			}
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0000B352 File Offset: 0x00009552
		public override IEnumerable<GameObject> GetRootGameObjects()
		{
			throw Assert.CreateException();
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0000B35C File Offset: 0x0000955C
		public void Initialize(DiContainer container)
		{
			Assert.IsNull(this._container);
			Assert.IsNull(this._injectableMonoBehaviours);
			this._container = container;
			this._injectableMonoBehaviours = new List<MonoBehaviour>();
			this.GetInjectableMonoBehaviours(this._injectableMonoBehaviours);
			foreach (MonoBehaviour monoBehaviour in this._injectableMonoBehaviours)
			{
				container.QueueForInject(monoBehaviour);
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0000B3E4 File Offset: 0x000095E4
		public void InstallDecoratorSceneBindings()
		{
			this._container.Bind<SceneDecoratorContext>().FromInstance(this);
			base.InstallSceneBindings(this._injectableMonoBehaviours);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0000B404 File Offset: 0x00009604
		public void InstallDecoratorInstallers()
		{
			base.InstallInstallers();
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0000B40C File Offset: 0x0000960C
		protected override void GetInjectableMonoBehaviours(List<MonoBehaviour> monoBehaviours)
		{
			ZenUtilInternal.GetInjectableMonoBehaviours(base.gameObject.scene, monoBehaviours);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0000B41F File Offset: 0x0000961F
		public void InstallLateDecoratorInstallers()
		{
			base.InstallInstallers(new List<InstallerBase>(), new List<Type>(), this._lateScriptableObjectInstallers, this._lateInstallers, this._lateInstallerPrefabs);
		}

		// Token: 0x040000AC RID: 172
		[SerializeField]
		private List<MonoInstaller> _lateInstallers = new List<MonoInstaller>();

		// Token: 0x040000AD RID: 173
		[SerializeField]
		private List<MonoInstaller> _lateInstallerPrefabs = new List<MonoInstaller>();

		// Token: 0x040000AE RID: 174
		[SerializeField]
		private List<ScriptableObjectInstaller> _lateScriptableObjectInstallers = new List<ScriptableObjectInstaller>();

		// Token: 0x040000AF RID: 175
		[FormerlySerializedAs("SceneName")]
		[SerializeField]
		private string _decoratedContractName;

		// Token: 0x040000B0 RID: 176
		private DiContainer _container;

		// Token: 0x040000B1 RID: 177
		private List<MonoBehaviour> _injectableMonoBehaviours;
	}
}
