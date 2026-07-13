using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000036 RID: 54
	public class FactorySubContainerBinder<TParam1, TParam2, TContract> : FactorySubContainerBinderWithParams<TContract>
	{
		// Token: 0x060001BB RID: 443 RVA: 0x00005259 File Offset: 0x00003459
		public FactorySubContainerBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo, object subIdentifier)
			: base(bindInfo, factoryBindInfo, subIdentifier)
		{
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00005264 File Offset: 0x00003464
		public ConditionCopyNonLazyBinder ByMethod(Action<DiContainer, TParam1, TParam2> installerMethod)
		{
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByMethod<TParam1, TParam2>(container, installerMethod));
			return new ConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x000052A4 File Offset: 0x000034A4
		public NameTransformConditionCopyNonLazyBinder ByNewPrefabMethod(global::UnityEngine.Object prefab, Action<DiContainer, TParam1, TParam2> installerMethod)
		{
			BindingUtil.AssertIsValidPrefab(prefab);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByNewPrefabMethod<TParam1, TParam2>(container, new PrefabProvider(prefab), gameObjectInfo, installerMethod));
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00005308 File Offset: 0x00003508
		public NameTransformConditionCopyNonLazyBinder ByNewPrefabResourceMethod(string resourcePath, Action<DiContainer, TParam1, TParam2> installerMethod)
		{
			BindingUtil.AssertIsValidResourcePath(resourcePath);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByNewPrefabMethod<TParam1, TParam2>(container, new PrefabProviderResource(resourcePath), gameObjectInfo, installerMethod));
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}
	}
}
