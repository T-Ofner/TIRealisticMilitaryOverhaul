using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000069 RID: 105
	public class SubContainerInstallerBindingFinalizer : ProviderBindingFinalizer
	{
		// Token: 0x060002DD RID: 733 RVA: 0x00008322 File Offset: 0x00006522
		public SubContainerInstallerBindingFinalizer(BindInfo bindInfo, Type installerType, object subIdentifier)
			: base(bindInfo)
		{
			this._subIdentifier = subIdentifier;
			this._installerType = installerType;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00008339 File Offset: 0x00006539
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

		// Token: 0x060002DF RID: 735 RVA: 0x00008372 File Offset: 0x00006572
		private ISubContainerCreator CreateContainerCreator(DiContainer container)
		{
			return new SubContainerCreatorCached(new SubContainerCreatorByInstaller(container, this._installerType));
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00008388 File Offset: 0x00006588
		private void FinalizeBindingConcrete(DiContainer container, List<Type> concreteTypes)
		{
			switch (base.GetScope())
			{
			case ScopeTypes.Transient:
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => new SubContainerDependencyProvider(concreteType, this._subIdentifier, this.CreateContainerCreator(container)));
				return;
			case ScopeTypes.Singleton:
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => container.SingletonProviderCreator.CreateProviderForSubContainerInstaller(concreteType, this.BindInfo.ConcreteIdentifier, this._installerType, this._subIdentifier));
				return;
			case ScopeTypes.Cached:
			{
				ISubContainerCreator containerCreator = this.CreateContainerCreator(container);
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => new SubContainerDependencyProvider(concreteType, this._subIdentifier, containerCreator));
				return;
			}
			default:
				throw Assert.CreateException();
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00008444 File Offset: 0x00006644
		private void FinalizeBindingSelf(DiContainer container)
		{
			switch (base.GetScope())
			{
			case ScopeTypes.Transient:
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => new SubContainerDependencyProvider(contractType, this._subIdentifier, this.CreateContainerCreator(container)));
				return;
			case ScopeTypes.Singleton:
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => container.SingletonProviderCreator.CreateProviderForSubContainerInstaller(contractType, this.BindInfo.ConcreteIdentifier, this._installerType, this._subIdentifier));
				return;
			case ScopeTypes.Cached:
			{
				ISubContainerCreator containerCreator = this.CreateContainerCreator(container);
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => new SubContainerDependencyProvider(contractType, this._subIdentifier, containerCreator));
				return;
			}
			default:
				throw Assert.CreateException();
			}
		}

		// Token: 0x0400005B RID: 91
		private readonly object _subIdentifier;

		// Token: 0x0400005C RID: 92
		private readonly Type _installerType;
	}
}
