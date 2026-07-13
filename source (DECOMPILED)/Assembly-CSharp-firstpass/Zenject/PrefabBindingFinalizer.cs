using System;
using System.Collections.Generic;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000064 RID: 100
	public class PrefabBindingFinalizer : ProviderBindingFinalizer
	{
		// Token: 0x060002C1 RID: 705 RVA: 0x00007761 File Offset: 0x00005961
		public PrefabBindingFinalizer(BindInfo bindInfo, GameObjectCreationParameters gameObjectBindInfo, global::UnityEngine.Object prefab, Func<Type, IPrefabInstantiator, IProvider> providerFactory)
			: base(bindInfo)
		{
			this._gameObjectBindInfo = gameObjectBindInfo;
			this._prefab = prefab;
			this._providerFactory = providerFactory;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00007780 File Offset: 0x00005980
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

		// Token: 0x060002C3 RID: 707 RVA: 0x000077BC File Offset: 0x000059BC
		private void FinalizeBindingConcrete(DiContainer container, List<Type> concreteTypes)
		{
			switch (base.GetScope())
			{
			case ScopeTypes.Transient:
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => this._providerFactory(concreteType, new PrefabInstantiator(container, this._gameObjectBindInfo, concreteType, this.BindInfo.Arguments, new PrefabProvider(this._prefab))));
				return;
			case ScopeTypes.Singleton:
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => container.SingletonProviderCreator.CreateProviderForPrefab(this._prefab, concreteType, this._gameObjectBindInfo, this.BindInfo.Arguments, this.BindInfo.ConcreteIdentifier, this._providerFactory));
				return;
			case ScopeTypes.Cached:
			{
				Type type = concreteTypes.OnlyOrDefault<Type>();
				if (type == null)
				{
					Assert.That(base.BindInfo.Arguments.IsEmpty<TypeValuePair>(), "Cannot provide arguments to prefab instantiator when using more than one concrete type");
				}
				PrefabInstantiatorCached prefabCreator = new PrefabInstantiatorCached(new PrefabInstantiator(container, this._gameObjectBindInfo, type, base.BindInfo.Arguments, new PrefabProvider(this._prefab)));
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => new CachedProvider(this._providerFactory(concreteType, prefabCreator)));
				return;
			}
			default:
				throw Assert.CreateException();
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x000078C4 File Offset: 0x00005AC4
		private void FinalizeBindingSelf(DiContainer container)
		{
			switch (base.GetScope())
			{
			case ScopeTypes.Transient:
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => this._providerFactory(contractType, new PrefabInstantiator(container, this._gameObjectBindInfo, contractType, this.BindInfo.Arguments, new PrefabProvider(this._prefab))));
				return;
			case ScopeTypes.Singleton:
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => container.SingletonProviderCreator.CreateProviderForPrefab(this._prefab, contractType, this._gameObjectBindInfo, this.BindInfo.Arguments, this.BindInfo.ConcreteIdentifier, this._providerFactory));
				return;
			case ScopeTypes.Cached:
			{
				Type type = base.BindInfo.ContractTypes.OnlyOrDefault<Type>();
				if (type == null)
				{
					Assert.That(base.BindInfo.Arguments.IsEmpty<TypeValuePair>(), "Cannot provide arguments to prefab instantiator when using more than one concrete type");
				}
				PrefabInstantiatorCached prefabCreator = new PrefabInstantiatorCached(new PrefabInstantiator(container, this._gameObjectBindInfo, type, base.BindInfo.Arguments, new PrefabProvider(this._prefab)));
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => new CachedProvider(this._providerFactory(contractType, prefabCreator)));
				return;
			}
			default:
				throw Assert.CreateException();
			}
		}

		// Token: 0x04000050 RID: 80
		private readonly GameObjectCreationParameters _gameObjectBindInfo;

		// Token: 0x04000051 RID: 81
		private readonly global::UnityEngine.Object _prefab;

		// Token: 0x04000052 RID: 82
		private readonly Func<Type, IPrefabInstantiator, IProvider> _providerFactory;
	}
}
