using System;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200003B RID: 59
	public class FactorySubContainerBinderWithParams<TContract> : FactorySubContainerBinderBase<TContract>
	{
		// Token: 0x060001DB RID: 475 RVA: 0x00005898 File Offset: 0x00003A98
		public FactorySubContainerBinderWithParams(BindInfo bindInfo, FactoryBindInfo factoryBindInfo, object subIdentifier)
			: base(bindInfo, factoryBindInfo, subIdentifier)
		{
		}

		// Token: 0x060001DC RID: 476 RVA: 0x000058A3 File Offset: 0x00003AA3
		public NameTransformConditionCopyNonLazyBinder ByNewPrefab<TInstaller>(global::UnityEngine.Object prefab) where TInstaller : IInstaller
		{
			return this.ByNewPrefab(typeof(TInstaller), prefab);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000058B8 File Offset: 0x00003AB8
		public NameTransformConditionCopyNonLazyBinder ByNewPrefab(Type installerType, global::UnityEngine.Object prefab)
		{
			BindingUtil.AssertIsValidPrefab(prefab);
			Assert.That(installerType.DerivesFrom<MonoInstaller>(), "Invalid installer type given during bind command.  Expected type '{0}' to derive from 'MonoInstaller'", installerType);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByNewPrefabWithParams(installerType, container, new PrefabProvider(prefab), gameObjectInfo));
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00005934 File Offset: 0x00003B34
		public NameTransformConditionCopyNonLazyBinder ByNewPrefabResource<TInstaller>(string resourcePath) where TInstaller : IInstaller
		{
			return this.ByNewPrefabResource(typeof(TInstaller), resourcePath);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00005948 File Offset: 0x00003B48
		public NameTransformConditionCopyNonLazyBinder ByNewPrefabResource(Type installerType, string resourcePath)
		{
			BindingUtil.AssertIsValidResourcePath(resourcePath);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByNewPrefabWithParams(installerType, container, new PrefabProviderResource(resourcePath), gameObjectInfo));
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}
	}
}
