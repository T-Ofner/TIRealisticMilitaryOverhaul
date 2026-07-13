using System;
using ModestTree.Util;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000038 RID: 56
	public class FactorySubContainerBinder<TParam1, TParam2, TParam3, TParam4, TContract> : FactorySubContainerBinderWithParams<TContract>
	{
		// Token: 0x060001C3 RID: 451 RVA: 0x00005479 File Offset: 0x00003679
		public FactorySubContainerBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo, object subIdentifier)
			: base(bindInfo, factoryBindInfo, subIdentifier)
		{
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00005484 File Offset: 0x00003684
		public ConditionCopyNonLazyBinder ByMethod(ModestTree.Util.Action<DiContainer, TParam1, TParam2, TParam3, TParam4> installerMethod)
		{
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByMethod<TParam1, TParam2, TParam3, TParam4>(container, installerMethod));
			return new ConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000054C4 File Offset: 0x000036C4
		public NameTransformConditionCopyNonLazyBinder ByNewPrefabMethod(global::UnityEngine.Object prefab, ModestTree.Util.Action<DiContainer, TParam1, TParam2, TParam3, TParam4> installerMethod)
		{
			BindingUtil.AssertIsValidPrefab(prefab);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByNewPrefabMethod<TParam1, TParam2, TParam3, TParam4>(container, new PrefabProvider(prefab), gameObjectInfo, installerMethod));
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00005528 File Offset: 0x00003728
		public NameTransformConditionCopyNonLazyBinder ByNewPrefabResourceMethod(string resourcePath, ModestTree.Util.Action<DiContainer, TParam1, TParam2, TParam3, TParam4> installerMethod)
		{
			BindingUtil.AssertIsValidResourcePath(resourcePath);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByNewPrefabMethod<TParam1, TParam2, TParam3, TParam4>(container, new PrefabProviderResource(resourcePath), gameObjectInfo, installerMethod));
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}
	}
}
