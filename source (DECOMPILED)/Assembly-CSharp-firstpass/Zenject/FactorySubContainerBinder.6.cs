using System;
using ModestTree.Util;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000039 RID: 57
	public class FactorySubContainerBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TContract> : FactorySubContainerBinderWithParams<TContract>
	{
		// Token: 0x060001C7 RID: 455 RVA: 0x00005589 File Offset: 0x00003789
		public FactorySubContainerBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo, object subIdentifier)
			: base(bindInfo, factoryBindInfo, subIdentifier)
		{
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00005594 File Offset: 0x00003794
		public ConditionCopyNonLazyBinder ByMethod(ModestTree.Util.Action<DiContainer, TParam1, TParam2, TParam3, TParam4, TParam5> installerMethod)
		{
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByMethod<TParam1, TParam2, TParam3, TParam4, TParam5>(container, installerMethod));
			return new ConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x000055D4 File Offset: 0x000037D4
		public NameTransformConditionCopyNonLazyBinder ByNewPrefabMethod(global::UnityEngine.Object prefab, ModestTree.Util.Action<DiContainer, TParam1, TParam2, TParam3, TParam4, TParam5> installerMethod)
		{
			BindingUtil.AssertIsValidPrefab(prefab);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByNewPrefabMethod<TParam1, TParam2, TParam3, TParam4, TParam5>(container, new PrefabProvider(prefab), gameObjectInfo, installerMethod));
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00005638 File Offset: 0x00003838
		public NameTransformConditionCopyNonLazyBinder ByNewPrefabResourceMethod(string resourcePath, ModestTree.Util.Action<DiContainer, TParam1, TParam2, TParam3, TParam4, TParam5> installerMethod)
		{
			BindingUtil.AssertIsValidResourcePath(resourcePath);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByNewPrefabMethod<TParam1, TParam2, TParam3, TParam4, TParam5>(container, new PrefabProviderResource(resourcePath), gameObjectInfo, installerMethod));
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}
	}
}
