using System;
using System.Collections.Generic;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200006B RID: 107
	public class SubContainerPrefabBindingFinalizer : ProviderBindingFinalizer
	{
		// Token: 0x060002E6 RID: 742 RVA: 0x000086D5 File Offset: 0x000068D5
		public SubContainerPrefabBindingFinalizer(BindInfo bindInfo, GameObjectCreationParameters gameObjectBindInfo, global::UnityEngine.Object prefab, object subIdentifier)
			: base(bindInfo)
		{
			this._gameObjectBindInfo = gameObjectBindInfo;
			this._prefab = prefab;
			this._subIdentifier = subIdentifier;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x000086F4 File Offset: 0x000068F4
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

		// Token: 0x060002E8 RID: 744 RVA: 0x00008730 File Offset: 0x00006930
		private void FinalizeBindingConcrete(DiContainer container, List<Type> concreteTypes)
		{
			switch (base.GetScope())
			{
			case ScopeTypes.Transient:
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => new SubContainerDependencyProvider(concreteType, this._subIdentifier, new SubContainerCreatorByNewPrefab(container, new PrefabProvider(this._prefab), this._gameObjectBindInfo)));
				return;
			case ScopeTypes.Singleton:
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => container.SingletonProviderCreator.CreateProviderForSubContainerPrefab(concreteType, this.BindInfo.ConcreteIdentifier, this._gameObjectBindInfo, this._prefab, this._subIdentifier));
				return;
			case ScopeTypes.Cached:
			{
				SubContainerCreatorCached containerCreator = new SubContainerCreatorCached(new SubContainerCreatorByNewPrefab(container, new PrefabProvider(this._prefab), this._gameObjectBindInfo));
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => new SubContainerDependencyProvider(concreteType, this._subIdentifier, containerCreator));
				return;
			}
			default:
				throw Assert.CreateException();
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00008804 File Offset: 0x00006A04
		private void FinalizeBindingSelf(DiContainer container)
		{
			switch (base.GetScope())
			{
			case ScopeTypes.Transient:
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => new SubContainerDependencyProvider(contractType, this._subIdentifier, new SubContainerCreatorByNewPrefab(container, new PrefabProvider(this._prefab), this._gameObjectBindInfo)));
				return;
			case ScopeTypes.Singleton:
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => container.SingletonProviderCreator.CreateProviderForSubContainerPrefab(contractType, this.BindInfo.ConcreteIdentifier, this._gameObjectBindInfo, this._prefab, this._subIdentifier));
				return;
			case ScopeTypes.Cached:
			{
				SubContainerCreatorCached containerCreator = new SubContainerCreatorCached(new SubContainerCreatorByNewPrefab(container, new PrefabProvider(this._prefab), this._gameObjectBindInfo));
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => new SubContainerDependencyProvider(contractType, this._subIdentifier, containerCreator));
				return;
			}
			default:
				throw Assert.CreateException();
			}
		}

		// Token: 0x0400005F RID: 95
		private readonly global::UnityEngine.Object _prefab;

		// Token: 0x04000060 RID: 96
		private readonly object _subIdentifier;

		// Token: 0x04000061 RID: 97
		private readonly GameObjectCreationParameters _gameObjectBindInfo;
	}
}
