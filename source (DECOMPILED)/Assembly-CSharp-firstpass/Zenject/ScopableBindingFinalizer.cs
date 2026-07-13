using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000067 RID: 103
	public class ScopableBindingFinalizer : ProviderBindingFinalizer
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x0000813C File Offset: 0x0000633C
		public ScopableBindingFinalizer(BindInfo bindInfo, SingletonTypes singletonType, object singletonSpecificId, Func<DiContainer, Type, IProvider> providerFactory)
			: base(bindInfo)
		{
			this._singletonType = singletonType;
			this._providerFactory = providerFactory;
			this._singletonSpecificId = singletonSpecificId;
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000815B File Offset: 0x0000635B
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

		// Token: 0x060002D9 RID: 729 RVA: 0x00008194 File Offset: 0x00006394
		private void FinalizeBindingConcrete(DiContainer container, List<Type> concreteTypes)
		{
			if (concreteTypes.IsEmpty<Type>())
			{
				return;
			}
			switch (base.GetScope())
			{
			case ScopeTypes.Transient:
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, this._providerFactory);
				return;
			case ScopeTypes.Singleton:
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => container.SingletonProviderCreator.CreateProviderStandard(new StandardSingletonDeclaration(concreteType, this.BindInfo.ConcreteIdentifier, this.BindInfo.Arguments, this._singletonType, this._singletonSpecificId), this._providerFactory));
				return;
			case ScopeTypes.Cached:
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => new CachedProvider(this._providerFactory(container, concreteType)));
				return;
			default:
				throw Assert.CreateException();
			}
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00008228 File Offset: 0x00006428
		private void FinalizeBindingSelf(DiContainer container)
		{
			switch (base.GetScope())
			{
			case ScopeTypes.Transient:
				base.RegisterProviderPerContract(container, this._providerFactory);
				return;
			case ScopeTypes.Singleton:
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => container.SingletonProviderCreator.CreateProviderStandard(new StandardSingletonDeclaration(contractType, this.BindInfo.ConcreteIdentifier, this.BindInfo.Arguments, this._singletonType, this._singletonSpecificId), this._providerFactory));
				return;
			case ScopeTypes.Cached:
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => new CachedProvider(this._providerFactory(container, contractType)));
				return;
			default:
				throw Assert.CreateException();
			}
		}

		// Token: 0x04000057 RID: 87
		private readonly SingletonTypes _singletonType;

		// Token: 0x04000058 RID: 88
		private readonly Func<DiContainer, Type, IProvider> _providerFactory;

		// Token: 0x04000059 RID: 89
		private readonly object _singletonSpecificId;
	}
}
