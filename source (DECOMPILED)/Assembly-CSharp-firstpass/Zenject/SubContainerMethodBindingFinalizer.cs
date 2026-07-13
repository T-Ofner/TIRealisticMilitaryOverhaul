using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200006A RID: 106
	public class SubContainerMethodBindingFinalizer : ProviderBindingFinalizer
	{
		// Token: 0x060002E2 RID: 738 RVA: 0x000084FB File Offset: 0x000066FB
		public SubContainerMethodBindingFinalizer(BindInfo bindInfo, Action<DiContainer> installMethod, object subIdentifier)
			: base(bindInfo)
		{
			this._subIdentifier = subIdentifier;
			this._installMethod = installMethod;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00008512 File Offset: 0x00006712
		protected override void OnFinalizeBinding(DiContainer container)
		{
			if (base.BindInfo.ToChoice == ToChoices.Self)
			{
				Assert.IsEmpty<Type>(base.BindInfo.ToTypes);
				this.FinalizeBindingSelf(container);
				return;
			}
			this.FinalizeBindingConcrete(container, base.BindInfo.ToTypes);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000854C File Offset: 0x0000674C
		private void FinalizeBindingConcrete(DiContainer container, List<Type> concreteTypes)
		{
			switch (base.GetScope())
			{
			case ScopeTypes.Transient:
				base.RegisterProvidersPerContractAndConcreteType(container, concreteTypes, (Type contractType, Type concreteType) => new SubContainerDependencyProvider(concreteType, this._subIdentifier, new SubContainerCreatorByMethod(container, this._installMethod)));
				return;
			case ScopeTypes.Singleton:
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => container.SingletonProviderCreator.CreateProviderForSubContainerMethod(concreteType, this.BindInfo.ConcreteIdentifier, this._installMethod, this._subIdentifier));
				return;
			case ScopeTypes.Cached:
			{
				SubContainerCreatorCached creator = new SubContainerCreatorCached(new SubContainerCreatorByMethod(container, this._installMethod));
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => new SubContainerDependencyProvider(concreteType, this._subIdentifier, creator));
				return;
			}
			default:
				throw Assert.CreateException();
			}
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00008614 File Offset: 0x00006814
		private void FinalizeBindingSelf(DiContainer container)
		{
			switch (base.GetScope())
			{
			case ScopeTypes.Transient:
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => new SubContainerDependencyProvider(contractType, this._subIdentifier, new SubContainerCreatorByMethod(container, this._installMethod)));
				return;
			case ScopeTypes.Singleton:
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => container.SingletonProviderCreator.CreateProviderForSubContainerMethod(contractType, this.BindInfo.ConcreteIdentifier, this._installMethod, this._subIdentifier));
				return;
			case ScopeTypes.Cached:
			{
				SubContainerCreatorCached containerCreator = new SubContainerCreatorCached(new SubContainerCreatorByMethod(container, this._installMethod));
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => new SubContainerDependencyProvider(contractType, this._subIdentifier, containerCreator));
				return;
			}
			default:
				throw Assert.CreateException();
			}
		}

		// Token: 0x0400005D RID: 93
		private readonly object _subIdentifier;

		// Token: 0x0400005E RID: 94
		private readonly Action<DiContainer> _installMethod;
	}
}
