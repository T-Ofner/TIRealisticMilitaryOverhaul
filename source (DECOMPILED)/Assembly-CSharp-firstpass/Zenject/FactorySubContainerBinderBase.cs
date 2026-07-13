using System;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200003A RID: 58
	public class FactorySubContainerBinderBase<TContract>
	{
		// Token: 0x060001CB RID: 459 RVA: 0x00005699 File Offset: 0x00003899
		public FactorySubContainerBinderBase(BindInfo bindInfo, FactoryBindInfo factoryBindInfo, object subIdentifier)
		{
			this.FactoryBindInfo = factoryBindInfo;
			this.SubIdentifier = subIdentifier;
			this.BindInfo = bindInfo;
			factoryBindInfo.ProviderFunc = null;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060001CC RID: 460 RVA: 0x000056BD File Offset: 0x000038BD
		// (set) Token: 0x060001CD RID: 461 RVA: 0x000056C5 File Offset: 0x000038C5
		private protected FactoryBindInfo FactoryBindInfo { protected get; private set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060001CE RID: 462 RVA: 0x000056CE File Offset: 0x000038CE
		// (set) Token: 0x060001CF RID: 463 RVA: 0x000056DB File Offset: 0x000038DB
		protected Func<DiContainer, IProvider> ProviderFunc
		{
			get
			{
				return this.FactoryBindInfo.ProviderFunc;
			}
			set
			{
				this.FactoryBindInfo.ProviderFunc = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x000056E9 File Offset: 0x000038E9
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x000056F1 File Offset: 0x000038F1
		private protected BindInfo BindInfo { protected get; private set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x000056FA File Offset: 0x000038FA
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x00005702 File Offset: 0x00003902
		private protected object SubIdentifier { protected get; private set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000570B File Offset: 0x0000390B
		protected Type ContractType
		{
			get
			{
				return typeof(TContract);
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00005717 File Offset: 0x00003917
		public ArgConditionCopyNonLazyBinder ByInstaller<TInstaller>() where TInstaller : InstallerBase
		{
			return this.ByInstaller(typeof(TInstaller));
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000572C File Offset: 0x0000392C
		public ArgConditionCopyNonLazyBinder ByInstaller(Type installerType)
		{
			Assert.That(installerType.DerivesFrom<InstallerBase>(), "Invalid installer type given during bind command.  Expected type '{0}' to derive from 'Installer<>'", installerType);
			this.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByInstaller(container, installerType, this.BindInfo.Arguments));
			return new ArgConditionCopyNonLazyBinder(this.BindInfo);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00005785 File Offset: 0x00003985
		public NameTransformConditionCopyNonLazyBinder ByNewPrefabInstaller<TInstaller>(global::UnityEngine.Object prefab) where TInstaller : InstallerBase
		{
			return this.ByNewPrefabInstaller(prefab, typeof(TInstaller));
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00005798 File Offset: 0x00003998
		public NameTransformConditionCopyNonLazyBinder ByNewPrefabInstaller(global::UnityEngine.Object prefab, Type installerType)
		{
			Assert.That(installerType.DerivesFrom<InstallerBase>(), "Invalid installer type given during bind command.  Expected type '{0}' to derive from 'Installer<>'", installerType);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			this.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByNewPrefabInstaller(container, new PrefabProvider(prefab), gameObjectInfo, installerType, this.BindInfo.Arguments));
			return new NameTransformConditionCopyNonLazyBinder(this.BindInfo, gameObjectInfo);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00005809 File Offset: 0x00003A09
		public NameTransformConditionCopyNonLazyBinder ByNewPrefabResourceInstaller<TInstaller>(string resourcePath) where TInstaller : InstallerBase
		{
			return this.ByNewPrefabResourceInstaller(resourcePath, typeof(TInstaller));
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000581C File Offset: 0x00003A1C
		public NameTransformConditionCopyNonLazyBinder ByNewPrefabResourceInstaller(string resourcePath, Type installerType)
		{
			BindingUtil.AssertIsValidResourcePath(resourcePath);
			Assert.That(installerType.DerivesFrom<InstallerBase>(), "Invalid installer type given during bind command.  Expected type '{0}' to derive from 'Installer<>'", installerType);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			this.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByNewPrefabInstaller(container, new PrefabProviderResource(resourcePath), gameObjectInfo, installerType, this.BindInfo.Arguments));
			return new NameTransformConditionCopyNonLazyBinder(this.BindInfo, gameObjectInfo);
		}
	}
}
