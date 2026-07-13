using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using UnityEngine;
using UnityEngine.Serialization;

namespace Zenject
{
	// Token: 0x020000A5 RID: 165
	public abstract class Context : MonoBehaviour
	{
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x00009FF9 File Offset: 0x000081F9
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x0000A001 File Offset: 0x00008201
		public IEnumerable<MonoInstaller> Installers
		{
			get
			{
				return this._installers;
			}
			set
			{
				this._installers.Clear();
				this._installers.AddRange(value);
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0000A01A File Offset: 0x0000821A
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x0000A022 File Offset: 0x00008222
		public IEnumerable<MonoInstaller> InstallerPrefabs
		{
			get
			{
				return this._installerPrefabs;
			}
			set
			{
				this._installerPrefabs.Clear();
				this._installerPrefabs.AddRange(value);
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0000A03B File Offset: 0x0000823B
		// (set) Token: 0x060003BB RID: 955 RVA: 0x0000A043 File Offset: 0x00008243
		public IEnumerable<ScriptableObjectInstaller> ScriptableObjectInstallers
		{
			get
			{
				return this._scriptableObjectInstallers;
			}
			set
			{
				this._scriptableObjectInstallers.Clear();
				this._scriptableObjectInstallers.AddRange(value);
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0000A05C File Offset: 0x0000825C
		// (set) Token: 0x060003BD RID: 957 RVA: 0x0000A064 File Offset: 0x00008264
		public IEnumerable<Type> NormalInstallerTypes
		{
			get
			{
				return this._normalInstallerTypes;
			}
			set
			{
				Assert.That(value.All<Type>((Type x) => x != null && x.DerivesFrom<InstallerBase>()));
				this._normalInstallerTypes.Clear();
				this._normalInstallerTypes.AddRange(value);
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060003BE RID: 958 RVA: 0x0000A0B2 File Offset: 0x000082B2
		// (set) Token: 0x060003BF RID: 959 RVA: 0x0000A0BA File Offset: 0x000082BA
		public IEnumerable<InstallerBase> NormalInstallers
		{
			get
			{
				return this._normalInstallers;
			}
			set
			{
				this._normalInstallers.Clear();
				this._normalInstallers.AddRange(value);
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060003C0 RID: 960
		public abstract DiContainer Container { get; }

		// Token: 0x060003C1 RID: 961
		public abstract IEnumerable<GameObject> GetRootGameObjects();

		// Token: 0x060003C2 RID: 962 RVA: 0x0000A0D3 File Offset: 0x000082D3
		public void AddNormalInstallerType(Type installerType)
		{
			Assert.IsNotNull(installerType);
			Assert.That(installerType.DerivesFrom<InstallerBase>());
			this._normalInstallerTypes.Add(installerType);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x0000A0F2 File Offset: 0x000082F2
		public void AddNormalInstaller(InstallerBase installer)
		{
			this._normalInstallers.Add(installer);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0000A100 File Offset: 0x00008300
		private void CheckInstallerPrefabTypes(List<MonoInstaller> installers, List<MonoInstaller> installerPrefabs)
		{
			foreach (MonoInstaller monoInstaller in installers)
			{
				Assert.IsNotNull(monoInstaller, "Found null installer in Context '{0}'", base.name);
			}
			foreach (MonoInstaller monoInstaller2 in installerPrefabs)
			{
				Assert.IsNotNull(monoInstaller2, "Found null prefab in Context");
				Assert.That(monoInstaller2.GetComponent<MonoInstaller>() != null, "Expected to find component with type 'MonoInstaller' on given installer prefab '{0}'", monoInstaller2.name);
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x0000A1B4 File Offset: 0x000083B4
		protected void InstallInstallers()
		{
			this.InstallInstallers(this._normalInstallers, this._normalInstallerTypes, this._scriptableObjectInstallers, this._installers, this._installerPrefabs);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0000A1DC File Offset: 0x000083DC
		protected void InstallInstallers(List<InstallerBase> normalInstallers, List<Type> normalInstallerTypes, List<ScriptableObjectInstaller> scriptableObjectInstallers, List<MonoInstaller> installers, List<MonoInstaller> installerPrefabs)
		{
			this.CheckInstallerPrefabTypes(installers, installerPrefabs);
			List<IInstaller> list = normalInstallers.Cast<IInstaller>().Concat<IInstaller>(scriptableObjectInstallers.Cast<IInstaller>()).Concat<IInstaller>(installers.Cast<IInstaller>())
				.ToList<IInstaller>();
			foreach (MonoInstaller monoInstaller in installerPrefabs)
			{
				Assert.IsNotNull(monoInstaller, "Found null installer prefab in '{0}'", base.GetType());
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(monoInstaller.gameObject);
				gameObject.transform.SetParent(base.transform, false);
				MonoInstaller component = gameObject.GetComponent<MonoInstaller>();
				Assert.IsNotNull(component, "Could not find installer component on prefab '{0}'", monoInstaller.name);
				list.Add(component);
			}
			foreach (Type type in normalInstallerTypes)
			{
				((InstallerBase)this.Container.Instantiate(type)).InstallBindings();
			}
			foreach (IInstaller installer in list)
			{
				Assert.IsNotNull(installer, "Found null installer in '{0}'", base.GetType());
				this.Container.Inject(installer);
				installer.InstallBindings();
			}
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0000A34C File Offset: 0x0000854C
		protected void InstallSceneBindings(List<MonoBehaviour> injectableMonoBehaviours)
		{
			foreach (ZenjectBinding zenjectBinding in injectableMonoBehaviours.OfType<ZenjectBinding>())
			{
				if (!(zenjectBinding == null) && zenjectBinding.Context == null)
				{
					this.InstallZenjectBinding(zenjectBinding);
				}
			}
			foreach (ZenjectBinding zenjectBinding2 in Resources.FindObjectsOfTypeAll<ZenjectBinding>())
			{
				if (!(zenjectBinding2 == null) && zenjectBinding2.Context == this)
				{
					this.InstallZenjectBinding(zenjectBinding2);
				}
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0000A3EC File Offset: 0x000085EC
		private void InstallZenjectBinding(ZenjectBinding binding)
		{
			if (!binding.enabled)
			{
				return;
			}
			if (binding.Components == null || binding.Components.IsEmpty<Component>())
			{
				Log.Warn("Found empty list of components on ZenjectBinding on object '{0}'", new object[] { binding.name });
				return;
			}
			string text = null;
			if (binding.Identifier.Trim().Length > 0)
			{
				text = binding.Identifier;
			}
			foreach (Component component in binding.Components)
			{
				ZenjectBinding.BindTypes bindType = binding.BindType;
				if (component == null)
				{
					Log.Warn("Found null component in ZenjectBinding on object '{0}'", new object[] { binding.name });
				}
				else
				{
					Type type = component.GetType();
					switch (bindType)
					{
					case ZenjectBinding.BindTypes.Self:
						this.Container.Bind(new Type[] { type }).WithId(text).FromInstance(component);
						break;
					case ZenjectBinding.BindTypes.AllInterfaces:
						this.Container.Bind(type.Interfaces().ToArray<Type>()).WithId(text).FromInstance(component);
						break;
					case ZenjectBinding.BindTypes.AllInterfacesAndSelf:
						this.Container.Bind(type.Interfaces().Concat<Type>(new Type[] { type }).ToArray<Type>()).WithId(text).FromInstance(component);
						break;
					case ZenjectBinding.BindTypes.BaseType:
						this.Container.Bind(new Type[] { type.BaseType() }).WithId(text).FromInstance(component);
						break;
					default:
						throw Assert.CreateException();
					}
				}
			}
		}

		// Token: 0x060003C9 RID: 969
		protected abstract void GetInjectableMonoBehaviours(List<MonoBehaviour> components);

		// Token: 0x04000093 RID: 147
		[FormerlySerializedAs("Installers")]
		[SerializeField]
		private List<MonoInstaller> _installers = new List<MonoInstaller>();

		// Token: 0x04000094 RID: 148
		[SerializeField]
		private List<MonoInstaller> _installerPrefabs = new List<MonoInstaller>();

		// Token: 0x04000095 RID: 149
		[SerializeField]
		private List<ScriptableObjectInstaller> _scriptableObjectInstallers = new List<ScriptableObjectInstaller>();

		// Token: 0x04000096 RID: 150
		private List<InstallerBase> _normalInstallers = new List<InstallerBase>();

		// Token: 0x04000097 RID: 151
		private List<Type> _normalInstallerTypes = new List<Type>();
	}
}
