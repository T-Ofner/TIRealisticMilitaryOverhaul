using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200004D RID: 77
	public abstract class FromBinder : ScopeArgConditionCopyNonLazyBinder
	{
		// Token: 0x0600021E RID: 542 RVA: 0x0000628C File Offset: 0x0000448C
		public FromBinder(BindInfo bindInfo, BindFinalizerWrapper finalizerWrapper)
			: base(bindInfo)
		{
			this.FinalizerWrapper = finalizerWrapper;
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000629C File Offset: 0x0000449C
		// (set) Token: 0x06000220 RID: 544 RVA: 0x000062A4 File Offset: 0x000044A4
		private protected BindFinalizerWrapper FinalizerWrapper { protected get; private set; }

		// Token: 0x1700002F RID: 47
		// (set) Token: 0x06000221 RID: 545 RVA: 0x000062AD File Offset: 0x000044AD
		protected IBindingFinalizer SubFinalizer
		{
			set
			{
				this.FinalizerWrapper.SubFinalizer = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000222 RID: 546 RVA: 0x000062BB File Offset: 0x000044BB
		protected IEnumerable<Type> AllParentTypes
		{
			get
			{
				return base.BindInfo.ContractTypes.Concat<Type>(base.BindInfo.ToTypes);
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000223 RID: 547 RVA: 0x000062D8 File Offset: 0x000044D8
		protected IEnumerable<Type> ConcreteTypes
		{
			get
			{
				if (base.BindInfo.ToChoice == ToChoices.Self)
				{
					return base.BindInfo.ContractTypes;
				}
				Assert.IsNotEmpty<Type>(base.BindInfo.ToTypes, "");
				return base.BindInfo.ToTypes;
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00006313 File Offset: 0x00004513
		public ScopeArgConditionCopyNonLazyBinder FromNew()
		{
			BindingUtil.AssertTypesAreNotComponents(this.ConcreteTypes);
			BindingUtil.AssertTypesAreNotAbstract(this.ConcreteTypes);
			return this;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000632C File Offset: 0x0000452C
		public ScopeConditionCopyNonLazyBinder FromResolve()
		{
			return this.FromResolve(null);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00006338 File Offset: 0x00004538
		public ScopeConditionCopyNonLazyBinder FromResolve(object subIdentifier)
		{
			base.BindInfo.RequireExplicitScope = false;
			this.SubFinalizer = new ScopableBindingFinalizer(base.BindInfo, SingletonTypes.FromResolve, subIdentifier, (DiContainer container, Type type) => new ResolveProvider(type, container, subIdentifier, false, InjectSources.Any));
			return new ScopeConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000638E File Offset: 0x0000458E
		public SubContainerBinder FromSubContainerResolve()
		{
			return this.FromSubContainerResolve(null);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00006397 File Offset: 0x00004597
		public SubContainerBinder FromSubContainerResolve(object subIdentifier)
		{
			base.BindInfo.RequireExplicitScope = true;
			return new SubContainerBinder(base.BindInfo, this.FinalizerWrapper, subIdentifier);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x000063B8 File Offset: 0x000045B8
		public ScopeArgConditionCopyNonLazyBinder FromFactory(Type factoryType)
		{
			Assert.That(factoryType.DerivesFrom<IFactory>());
			base.BindInfo.RequireExplicitScope = true;
			this.SubFinalizer = new ScopableBindingFinalizer(base.BindInfo, SingletonTypes.FromFactory, factoryType, (DiContainer container, Type type) => new UntypedFactoryProvider(factoryType, container, this.BindInfo.Arguments));
			return new ScopeArgConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00006424 File Offset: 0x00004624
		public ScopeArgConditionCopyNonLazyBinder FromNewComponentOn(GameObject gameObject)
		{
			BindingUtil.AssertIsValidGameObject(gameObject);
			BindingUtil.AssertIsComponent(this.ConcreteTypes);
			BindingUtil.AssertTypesAreNotAbstract(this.ConcreteTypes);
			base.BindInfo.RequireExplicitScope = true;
			this.SubFinalizer = new ScopableBindingFinalizer(base.BindInfo, SingletonTypes.FromComponentGameObject, gameObject, (DiContainer container, Type type) => new AddToExistingGameObjectComponentProvider(gameObject, container, type, this.BindInfo.ConcreteIdentifier, this.BindInfo.Arguments));
			return new ScopeArgConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x000064A4 File Offset: 0x000046A4
		public ScopeArgConditionCopyNonLazyBinder FromNewComponentOn(Func<InjectContext, GameObject> gameObjectGetter)
		{
			BindingUtil.AssertIsComponent(this.ConcreteTypes);
			BindingUtil.AssertTypesAreNotAbstract(this.ConcreteTypes);
			base.BindInfo.RequireExplicitScope = true;
			this.SubFinalizer = new ScopableBindingFinalizer(base.BindInfo, SingletonTypes.FromComponentGameObject, gameObjectGetter, (DiContainer container, Type type) => new AddToExistingGameObjectComponentProviderGetter(gameObjectGetter, container, type, this.BindInfo.ConcreteIdentifier, this.BindInfo.Arguments));
			return new ScopeArgConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00006518 File Offset: 0x00004718
		public ArgConditionCopyNonLazyBinder FromNewComponentSibling()
		{
			BindingUtil.AssertIsComponent(this.ConcreteTypes);
			BindingUtil.AssertTypesAreNotAbstract(this.ConcreteTypes);
			base.BindInfo.RequireExplicitScope = true;
			this.SubFinalizer = new SingleProviderBindingFinalizer(base.BindInfo, (DiContainer container, Type type) => new AddToCurrentGameObjectComponentProvider(container, type, base.BindInfo.ConcreteIdentifier, base.BindInfo.Arguments));
			return new ArgConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000656F File Offset: 0x0000476F
		public NameTransformScopeArgConditionCopyNonLazyBinder FromNewComponentOnNewGameObject()
		{
			return this.FromNewComponentOnNewGameObject(new GameObjectCreationParameters());
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000657C File Offset: 0x0000477C
		internal NameTransformScopeArgConditionCopyNonLazyBinder FromNewComponentOnNewGameObject(GameObjectCreationParameters gameObjectInfo)
		{
			BindingUtil.AssertIsComponent(this.ConcreteTypes);
			BindingUtil.AssertTypesAreNotAbstract(this.ConcreteTypes);
			base.BindInfo.RequireExplicitScope = true;
			this.SubFinalizer = new ScopableBindingFinalizer(base.BindInfo, SingletonTypes.FromGameObject, gameObjectInfo, (DiContainer container, Type type) => new AddToNewGameObjectComponentProvider(container, type, this.BindInfo.ConcreteIdentifier, this.BindInfo.Arguments, gameObjectInfo));
			return new NameTransformScopeArgConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x000065F4 File Offset: 0x000047F4
		public NameTransformScopeArgConditionCopyNonLazyBinder FromNewComponentOnNewPrefabResource(string resourcePath)
		{
			return this.FromNewComponentOnNewPrefabResource(resourcePath, new GameObjectCreationParameters());
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00006604 File Offset: 0x00004804
		internal NameTransformScopeArgConditionCopyNonLazyBinder FromNewComponentOnNewPrefabResource(string resourcePath, GameObjectCreationParameters gameObjectInfo)
		{
			BindingUtil.AssertIsValidResourcePath(resourcePath);
			BindingUtil.AssertIsComponent(this.ConcreteTypes);
			BindingUtil.AssertTypesAreNotAbstract(this.ConcreteTypes);
			base.BindInfo.RequireExplicitScope = true;
			this.SubFinalizer = new PrefabResourceBindingFinalizer(base.BindInfo, gameObjectInfo, resourcePath, (Type contractType, IPrefabInstantiator instantiator) => new InstantiateOnPrefabComponentProvider(contractType, instantiator));
			return new NameTransformScopeArgConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00006677 File Offset: 0x00004877
		public NameTransformScopeArgConditionCopyNonLazyBinder FromNewComponentOnNewPrefab(global::UnityEngine.Object prefab)
		{
			return this.FromNewComponentOnNewPrefab(prefab, new GameObjectCreationParameters());
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00006688 File Offset: 0x00004888
		internal NameTransformScopeArgConditionCopyNonLazyBinder FromNewComponentOnNewPrefab(global::UnityEngine.Object prefab, GameObjectCreationParameters gameObjectInfo)
		{
			BindingUtil.AssertIsValidPrefab(prefab);
			BindingUtil.AssertIsComponent(this.ConcreteTypes);
			BindingUtil.AssertTypesAreNotAbstract(this.ConcreteTypes);
			base.BindInfo.RequireExplicitScope = true;
			this.SubFinalizer = new PrefabBindingFinalizer(base.BindInfo, gameObjectInfo, prefab, (Type contractType, IPrefabInstantiator instantiator) => new InstantiateOnPrefabComponentProvider(contractType, instantiator));
			return new NameTransformScopeArgConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x000066FB File Offset: 0x000048FB
		public NameTransformScopeArgConditionCopyNonLazyBinder FromComponentInNewPrefab(global::UnityEngine.Object prefab)
		{
			return this.FromComponentInNewPrefab(prefab, new GameObjectCreationParameters());
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000670C File Offset: 0x0000490C
		internal NameTransformScopeArgConditionCopyNonLazyBinder FromComponentInNewPrefab(global::UnityEngine.Object prefab, GameObjectCreationParameters gameObjectInfo)
		{
			BindingUtil.AssertIsValidPrefab(prefab);
			BindingUtil.AssertIsInterfaceOrComponent(this.AllParentTypes);
			base.BindInfo.RequireExplicitScope = true;
			this.SubFinalizer = new PrefabBindingFinalizer(base.BindInfo, gameObjectInfo, prefab, (Type contractType, IPrefabInstantiator instantiator) => new GetFromPrefabComponentProvider(contractType, instantiator));
			return new NameTransformScopeArgConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00006774 File Offset: 0x00004974
		public NameTransformScopeArgConditionCopyNonLazyBinder FromComponentInNewPrefabResource(string resourcePath)
		{
			return this.FromComponentInNewPrefabResource(resourcePath, new GameObjectCreationParameters());
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00006784 File Offset: 0x00004984
		internal NameTransformScopeArgConditionCopyNonLazyBinder FromComponentInNewPrefabResource(string resourcePath, GameObjectCreationParameters gameObjectInfo)
		{
			BindingUtil.AssertIsValidResourcePath(resourcePath);
			BindingUtil.AssertIsInterfaceOrComponent(this.AllParentTypes);
			base.BindInfo.RequireExplicitScope = true;
			this.SubFinalizer = new PrefabResourceBindingFinalizer(base.BindInfo, gameObjectInfo, resourcePath, (Type contractType, IPrefabInstantiator instantiator) => new GetFromPrefabComponentProvider(contractType, instantiator));
			return new NameTransformScopeArgConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x000067EC File Offset: 0x000049EC
		public ScopeArgConditionCopyNonLazyBinder FromNewScriptableObjectResource(string resourcePath)
		{
			return this.FromScriptableObjectResourceInternal(resourcePath, true);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x000067F6 File Offset: 0x000049F6
		public ScopeArgConditionCopyNonLazyBinder FromScriptableObjectResource(string resourcePath)
		{
			return this.FromScriptableObjectResourceInternal(resourcePath, false);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00006800 File Offset: 0x00004A00
		private ScopeArgConditionCopyNonLazyBinder FromScriptableObjectResourceInternal(string resourcePath, bool createNew)
		{
			BindingUtil.AssertIsValidResourcePath(resourcePath);
			BindingUtil.AssertIsInterfaceOrScriptableObject(this.AllParentTypes);
			base.BindInfo.RequireExplicitScope = true;
			this.SubFinalizer = new ScopableBindingFinalizer(base.BindInfo, createNew ? SingletonTypes.FromNewScriptableObjectResource : SingletonTypes.FromScriptableObjectResource, resourcePath.ToLower(), (DiContainer container, Type type) => new ScriptableObjectResourceProvider(resourcePath, type, container, this.BindInfo.ConcreteIdentifier, this.BindInfo.Arguments, createNew));
			return new ScopeArgConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000688C File Offset: 0x00004A8C
		public ScopeConditionCopyNonLazyBinder FromResource(string resourcePath)
		{
			BindingUtil.AssertDerivesFromUnityObject(this.ConcreteTypes);
			base.BindInfo.RequireExplicitScope = false;
			this.SubFinalizer = new ScopableBindingFinalizer(base.BindInfo, SingletonTypes.FromResource, resourcePath.ToLower(), (DiContainer _, Type type) => new ResourceProvider(resourcePath, type));
			return new ScopeConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x000068F4 File Offset: 0x00004AF4
		public ScopeArgConditionCopyNonLazyBinder FromMethodUntyped(Func<InjectContext, object> method)
		{
			base.BindInfo.RequireExplicitScope = false;
			this.SubFinalizer = new ScopableBindingFinalizer(base.BindInfo, SingletonTypes.FromMethod, new SingletonImplIds.ToMethod(method), (DiContainer container, Type type) => new MethodProviderUntyped(method, container));
			return this;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00006944 File Offset: 0x00004B44
		protected ScopeArgConditionCopyNonLazyBinder FromMethodBase<TConcrete>(Func<InjectContext, TConcrete> method)
		{
			BindingUtil.AssertIsDerivedFromTypes(typeof(TConcrete), this.AllParentTypes);
			base.BindInfo.RequireExplicitScope = false;
			this.SubFinalizer = new ScopableBindingFinalizer(base.BindInfo, SingletonTypes.FromMethod, new SingletonImplIds.ToMethod(method), (DiContainer container, Type type) => new MethodProvider<TConcrete>(method, container));
			return this;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x000069AC File Offset: 0x00004BAC
		protected ScopeArgConditionCopyNonLazyBinder FromMethodMultipleBase<TConcrete>(Func<InjectContext, IEnumerable<TConcrete>> method)
		{
			BindingUtil.AssertIsDerivedFromTypes(typeof(TConcrete), this.AllParentTypes);
			base.BindInfo.RequireExplicitScope = false;
			this.SubFinalizer = new ScopableBindingFinalizer(base.BindInfo, SingletonTypes.FromMethod, new SingletonImplIds.ToMethod(method), (DiContainer container, Type type) => new MethodProviderMultiple<TConcrete>(method, container));
			return this;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00006A14 File Offset: 0x00004C14
		protected ScopeArgConditionCopyNonLazyBinder FromFactoryBase<TConcrete, TFactory>() where TFactory : IFactory<TConcrete>
		{
			BindingUtil.AssertIsDerivedFromTypes(typeof(TConcrete), this.AllParentTypes);
			base.BindInfo.RequireExplicitScope = false;
			this.SubFinalizer = new ScopableBindingFinalizer(base.BindInfo, SingletonTypes.FromFactory, typeof(TFactory), (DiContainer container, Type type) => new FactoryProvider<TConcrete, TFactory>(container, base.BindInfo.Arguments));
			return new ScopeArgConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00006A78 File Offset: 0x00004C78
		protected ScopeConditionCopyNonLazyBinder FromResolveGetterBase<TObj, TResult>(object identifier, Func<TObj, TResult> method)
		{
			BindingUtil.AssertIsDerivedFromTypes(typeof(TResult), this.AllParentTypes);
			base.BindInfo.RequireExplicitScope = false;
			this.SubFinalizer = new ScopableBindingFinalizer(base.BindInfo, SingletonTypes.FromGetter, new SingletonImplIds.ToGetter(identifier, method), (DiContainer container, Type type) => new GetterProvider<TObj, TResult>(identifier, method, container));
			return new ScopeConditionCopyNonLazyBinder(base.BindInfo);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00006AF8 File Offset: 0x00004CF8
		protected ScopeConditionCopyNonLazyBinder FromInstanceBase(object instance)
		{
			BindingUtil.AssertInstanceDerivesFromOrEqual(instance, this.AllParentTypes);
			base.BindInfo.RequireExplicitScope = false;
			this.SubFinalizer = new ScopableBindingFinalizer(base.BindInfo, SingletonTypes.FromInstance, instance, (DiContainer container, Type type) => new InstanceProvider(type, instance, container));
			return new ScopeConditionCopyNonLazyBinder(base.BindInfo);
		}
	}
}
