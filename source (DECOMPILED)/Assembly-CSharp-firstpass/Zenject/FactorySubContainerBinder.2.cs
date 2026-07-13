using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000035 RID: 53
	public class FactorySubContainerBinder<TParam1, TContract> : FactorySubContainerBinderWithParams<TContract>
	{
		// Token: 0x060001B7 RID: 439 RVA: 0x00005146 File Offset: 0x00003346
		public FactorySubContainerBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo, object subIdentifier)
			: base(bindInfo, factoryBindInfo, subIdentifier)
		{
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00005154 File Offset: 0x00003354
		public ConditionCopyNonLazyBinder ByMethod(Action<DiContainer, TParam1> installerMethod)
		{
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByMethod<TParam1>(container, installerMethod));
			return new ConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00005194 File Offset: 0x00003394
		public NameTransformConditionCopyNonLazyBinder ByNewPrefabMethod(global::UnityEngine.Object prefab, Action<DiContainer, TParam1> installerMethod)
		{
			BindingUtil.AssertIsValidPrefab(prefab);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByNewPrefabMethod<TParam1>(container, new PrefabProvider(prefab), gameObjectInfo, installerMethod));
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x000051F8 File Offset: 0x000033F8
		public NameTransformConditionCopyNonLazyBinder ByNewPrefabResourceMethod(string resourcePath, Action<DiContainer, TParam1> installerMethod)
		{
			BindingUtil.AssertIsValidResourcePath(resourcePath);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByNewPrefabMethod<TParam1>(container, new PrefabProviderResource(resourcePath), gameObjectInfo, installerMethod));
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}
	}
}
