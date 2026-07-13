using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000037 RID: 55
	public class FactorySubContainerBinder<TParam1, TParam2, TParam3, TContract> : FactorySubContainerBinderWithParams<TContract>
	{
		// Token: 0x060001BF RID: 447 RVA: 0x00005369 File Offset: 0x00003569
		public FactorySubContainerBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo, object subIdentifier)
			: base(bindInfo, factoryBindInfo, subIdentifier)
		{
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00005374 File Offset: 0x00003574
		public ConditionCopyNonLazyBinder ByMethod(Action<DiContainer, TParam1, TParam2, TParam3> installerMethod)
		{
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByMethod<TParam1, TParam2, TParam3>(container, installerMethod));
			return new ConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x000053B4 File Offset: 0x000035B4
		public NameTransformConditionCopyNonLazyBinder ByNewPrefabMethod(global::UnityEngine.Object prefab, Action<DiContainer, TParam1, TParam2, TParam3> installerMethod)
		{
			BindingUtil.AssertIsValidPrefab(prefab);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByNewPrefabMethod<TParam1, TParam2, TParam3>(container, new PrefabProvider(prefab), gameObjectInfo, installerMethod));
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00005418 File Offset: 0x00003618
		public NameTransformConditionCopyNonLazyBinder ByNewPrefabResourceMethod(string resourcePath, Action<DiContainer, TParam1, TParam2, TParam3> installerMethod)
		{
			BindingUtil.AssertIsValidResourcePath(resourcePath);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			base.ProviderFunc = (DiContainer container) => new SubContainerDependencyProvider(this.ContractType, this.SubIdentifier, new SubContainerCreatorByNewPrefabMethod<TParam1, TParam2, TParam3>(container, new PrefabProviderResource(resourcePath), gameObjectInfo, installerMethod));
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}
	}
}
