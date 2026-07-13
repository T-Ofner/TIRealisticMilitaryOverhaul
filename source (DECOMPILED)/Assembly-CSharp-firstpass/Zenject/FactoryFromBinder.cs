using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200002E RID: 46
	public class FactoryFromBinder<TContract> : FactoryFromBinderBase<TContract>
	{
		// Token: 0x06000180 RID: 384 RVA: 0x0000498C File Offset: 0x00002B8C
		public FactoryFromBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00004996 File Offset: 0x00002B96
		public ConditionCopyNonLazyBinder FromResolveGetter<TObj>(Func<TObj, TContract> method)
		{
			return this.FromResolveGetter<TObj>(null, method);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x000049A0 File Offset: 0x00002BA0
		public ConditionCopyNonLazyBinder FromResolveGetter<TObj>(object subIdentifier, Func<TObj, TContract> method)
		{
			base.FactoryBindInfo.ProviderFunc = (DiContainer container) => new GetterProvider<TObj, TContract>(subIdentifier, method, container);
			return this;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x000049DC File Offset: 0x00002BDC
		public ConditionCopyNonLazyBinder FromMethod(Func<DiContainer, TContract> method)
		{
			base.ProviderFunc = (DiContainer container) => new MethodProviderWithContainer<TContract>(method);
			return this;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00004A0C File Offset: 0x00002C0C
		public ConditionCopyNonLazyBinder FromInstance(object instance)
		{
			BindingUtil.AssertInstanceDerivesFromOrEqual(instance, base.AllParentTypes);
			base.ProviderFunc = (DiContainer container) => new InstanceProvider(this.ContractType, instance, container);
			return this;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00004A51 File Offset: 0x00002C51
		public ArgConditionCopyNonLazyBinder FromFactory<TSubFactory>() where TSubFactory : IFactory<TContract>
		{
			base.ProviderFunc = (DiContainer container) => new FactoryProvider<TContract, TSubFactory>(container, base.BindInfo.Arguments);
			return new ArgConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00004A70 File Offset: 0x00002C70
		public ConditionCopyNonLazyBinder FromIFactoryResolve()
		{
			return this.FromIFactoryResolve(null);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00004A7C File Offset: 0x00002C7C
		public ConditionCopyNonLazyBinder FromIFactoryResolve(object subIdentifier)
		{
			base.ProviderFunc = (DiContainer container) => new IFactoryResolveProvider<TContract>(container, subIdentifier);
			return new ConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00004AB3 File Offset: 0x00002CB3
		public FactorySubContainerBinder<TContract> FromSubContainerResolve()
		{
			return this.FromSubContainerResolve(null);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00004ABC File Offset: 0x00002CBC
		public FactorySubContainerBinder<TContract> FromSubContainerResolve(object subIdentifier)
		{
			return new FactorySubContainerBinder<TContract>(base.BindInfo, base.FactoryBindInfo, subIdentifier);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00004AD0 File Offset: 0x00002CD0
		public ConditionCopyNonLazyBinder FromComponentInHierarchy()
		{
			BindingUtil.AssertIsInterfaceOrComponent(base.ContractType);
			return this.FromMethod(delegate(DiContainer container)
			{
				List<TContract> list = container.Resolve<Context>().GetRootGameObjects().SelectMany<GameObject, TContract>((GameObject x) => x.GetComponentsInChildren<TContract>())
					.ToList<TContract>();
				Assert.That(!list.IsEmpty<TContract>(), "Found zero matches when looking up type '{0}' using FromComponentInHierarchy for factory", base.ContractType);
				Assert.That(list.Count<TContract>() == 1, "Found multiple matches when looking up type '{0}' using FromComponentInHierarchy for factory.  Only expected to find one!", base.ContractType);
				return list.Single<TContract>();
			});
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00004AF0 File Offset: 0x00002CF0
		public ConditionCopyNonLazyBinder FromResource(string resourcePath)
		{
			BindingUtil.AssertDerivesFromUnityObject(base.ContractType);
			base.ProviderFunc = (DiContainer container) => new ResourceProvider(resourcePath, this.ContractType);
			return this;
		}
	}
}
