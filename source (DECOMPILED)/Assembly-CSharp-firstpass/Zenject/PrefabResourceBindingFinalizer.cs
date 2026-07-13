using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000065 RID: 101
	public class PrefabResourceBindingFinalizer : ProviderBindingFinalizer
	{
		// Token: 0x060002C5 RID: 709 RVA: 0x000079D3 File Offset: 0x00005BD3
		public PrefabResourceBindingFinalizer(BindInfo bindInfo, GameObjectCreationParameters gameObjectBindInfo, string resourcePath, Func<Type, IPrefabInstantiator, IProvider> providerFactory)
			: base(bindInfo)
		{
			this._gameObjectBindInfo = gameObjectBindInfo;
			this._resourcePath = resourcePath;
			this._providerFactory = providerFactory;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x000079F2 File Offset: 0x00005BF2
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

		// Token: 0x060002C7 RID: 711 RVA: 0x00007A2C File Offset: 0x00005C2C
		private void FinalizeBindingConcrete(DiContainer container, List<Type> concreteTypes)
		{
			switch (base.GetScope())
			{
			case ScopeTypes.Transient:
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => this._providerFactory(concreteType, new PrefabInstantiator(container, this._gameObjectBindInfo, concreteType, this.BindInfo.Arguments, new PrefabProviderResource(this._resourcePath))));
				return;
			case ScopeTypes.Singleton:
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => container.SingletonProviderCreator.CreateProviderForPrefabResource(this._resourcePath, concreteType, this._gameObjectBindInfo, this.BindInfo.Arguments, this.BindInfo.ConcreteIdentifier, this._providerFactory));
				return;
			case ScopeTypes.Cached:
			{
				Type type = concreteTypes.OnlyOrDefault<Type>();
				if (type == null)
				{
					Assert.That(base.BindInfo.Arguments.IsEmpty<TypeValuePair>(), "Cannot provide arguments to prefab instantiator when using more than one concrete type");
				}
				PrefabInstantiatorCached prefabCreator = new PrefabInstantiatorCached(new PrefabInstantiator(container, this._gameObjectBindInfo, type, base.BindInfo.Arguments, new PrefabProviderResource(this._resourcePath)));
				base.RegisterProvidersForAllContractsPerConcreteType(container, concreteTypes, (DiContainer _, Type concreteType) => new CachedProvider(this._providerFactory(concreteType, prefabCreator)));
				return;
			}
			default:
				throw Assert.CreateException();
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00007B34 File Offset: 0x00005D34
		private void FinalizeBindingSelf(DiContainer container)
		{
			switch (base.GetScope())
			{
			case ScopeTypes.Transient:
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => this._providerFactory(contractType, new PrefabInstantiator(container, this._gameObjectBindInfo, contractType, this.BindInfo.Arguments, new PrefabProviderResource(this._resourcePath))));
				return;
			case ScopeTypes.Singleton:
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => container.SingletonProviderCreator.CreateProviderForPrefabResource(this._resourcePath, contractType, this._gameObjectBindInfo, this.BindInfo.Arguments, this.BindInfo.ConcreteIdentifier, this._providerFactory));
				return;
			case ScopeTypes.Cached:
			{
				Type type = base.BindInfo.ContractTypes.OnlyOrDefault<Type>();
				if (type == null)
				{
					Assert.That(base.BindInfo.Arguments.IsEmpty<TypeValuePair>(), "Cannot provide arguments to prefab instantiator when using more than one concrete type");
				}
				PrefabInstantiatorCached prefabCreator = new PrefabInstantiatorCached(new PrefabInstantiator(container, this._gameObjectBindInfo, type, base.BindInfo.Arguments, new PrefabProviderResource(this._resourcePath)));
				base.RegisterProviderPerContract(container, (DiContainer _, Type contractType) => new CachedProvider(this._providerFactory(contractType, prefabCreator)));
				return;
			}
			default:
				throw Assert.CreateException();
			}
		}

		// Token: 0x04000053 RID: 83
		private readonly GameObjectCreationParameters _gameObjectBindInfo;

		// Token: 0x04000054 RID: 84
		private readonly string _resourcePath;

		// Token: 0x04000055 RID: 85
		private readonly Func<Type, IPrefabInstantiator, IProvider> _providerFactory;
	}
}
