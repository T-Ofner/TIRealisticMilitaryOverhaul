using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200006C RID: 108
	public class SubContainerPrefabResourceBindingFinalizer : ProviderBindingFinalizer
	{
		// Token: 0x060002EA RID: 746 RVA: 0x000088D3 File Offset: 0x00006AD3
		public SubContainerPrefabResourceBindingFinalizer(BindInfo bindInfo, GameObjectCreationParameters gameObjectBindInfo, string resourcePath, object subIdentifier)
			: base(bindInfo)
		{
			this._gameObjectBindInfo = gameObjectBindInfo;
			this._subIdentifier = subIdentifier;
			this._resourcePath = resourcePath;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x000088F2 File Offset: 0x00006AF2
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

		// Token: 0x060002EC RID: 748 RVA: 0x0000892C File Offset: 0x00006B2C
		private void FinalizeBindingConcrete(DiContainer container, List<Type> concreteTypes)
		{
			switch (base.GetScope())
			{
			case ScopeTypes.Transient:
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => new SubContainerDependencyProvider(concreteType, this._subIdentifier, new SubContainerCreatorByNewPrefab(container, new PrefabProviderResource(this._resourcePath), this._gameObjectBindInfo)));
				return;
			case ScopeTypes.Singleton:
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => container.SingletonProviderCreator.CreateProviderForSubContainerPrefabResource(concreteType, this.BindInfo.ConcreteIdentifier, this._gameObjectBindInfo, this._resourcePath, this._subIdentifier));
				return;
			case ScopeTypes.Cached:
			{
				SubContainerCreatorCached containerCreator = new SubContainerCreatorCached(new SubContainerCreatorByNewPrefab(container, new PrefabProviderResource(this._resourcePath), this._gameObjectBindInfo));
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => new SubContainerDependencyProvider(concreteType, this._subIdentifier, containerCreator));
				return;
			}
			default:
				throw Assert.CreateException();
			}
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00008A00 File Offset: 0x00006C00
		private void FinalizeBindingSelf(DiContainer container)
		{
			switch (base.GetScope())
			{
			case ScopeTypes.Transient:
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => new SubContainerDependencyProvider(contractType, this._subIdentifier, new SubContainerCreatorByNewPrefab(container, new PrefabProviderResource(this._resourcePath), this._gameObjectBindInfo)));
				return;
			case ScopeTypes.Singleton:
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => container.SingletonProviderCreator.CreateProviderForSubContainerPrefabResource(contractType, this.BindInfo.ConcreteIdentifier, this._gameObjectBindInfo, this._resourcePath, this._subIdentifier));
				return;
			case ScopeTypes.Cached:
			{
				SubContainerCreatorCached containerCreator = new SubContainerCreatorCached(new SubContainerCreatorByNewPrefab(container, new PrefabProviderResource(this._resourcePath), this._gameObjectBindInfo));
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => new SubContainerDependencyProvider(contractType, this._subIdentifier, containerCreator));
				return;
			}
			default:
				throw Assert.CreateException();
			}
		}

		// Token: 0x04000062 RID: 98
		private readonly string _resourcePath;

		// Token: 0x04000063 RID: 99
		private readonly object _subIdentifier;

		// Token: 0x04000064 RID: 100
		private readonly GameObjectCreationParameters _gameObjectBindInfo;
	}
}
