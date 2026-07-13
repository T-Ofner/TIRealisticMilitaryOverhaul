using System;
using System.Collections.Generic;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200003C RID: 60
	public class FactoryFromBinderBase<TContract> : ArgConditionCopyNonLazyBinder
	{
		// Token: 0x060001E0 RID: 480 RVA: 0x000059A9 File Offset: 0x00003BA9
		public FactoryFromBinderBase(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo)
		{
			this.FactoryBindInfo = factoryBindInfo;
			factoryBindInfo.ProviderFunc = (DiContainer container) => new TransientProvider(this.ContractType, container, base.BindInfo.Arguments, null, base.BindInfo.ContextInfo);
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x000059CB File Offset: 0x00003BCB
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x000059D3 File Offset: 0x00003BD3
		private protected FactoryBindInfo FactoryBindInfo { protected get; private set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x000059DC File Offset: 0x00003BDC
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x000059E9 File Offset: 0x00003BE9
		protected Func<DiContainer, IProvider> ProviderFunc
		{
			get
			{
				return this.FactoryBindInfo.ProviderFunc;
			}
			set
			{
				this.FactoryBindInfo.ProviderFunc = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x000059F7 File Offset: 0x00003BF7
		protected Type ContractType
		{
			get
			{
				return typeof(TContract);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x00005A03 File Offset: 0x00003C03
		public IEnumerable<Type> AllParentTypes
		{
			get
			{
				yield return this.ContractType;
				foreach (Type type in base.BindInfo.ToTypes)
				{
					yield return type;
				}
				List<Type>.Enumerator enumerator = default(List<Type>.Enumerator);
				yield break;
				yield break;
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00005A13 File Offset: 0x00003C13
		public ConditionCopyNonLazyBinder FromNew()
		{
			BindingUtil.AssertIsNotComponent(this.ContractType);
			BindingUtil.AssertIsNotAbstract(this.ContractType);
			return this;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00005A2C File Offset: 0x00003C2C
		public ConditionCopyNonLazyBinder FromResolve()
		{
			return this.FromResolve(null);
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00005A38 File Offset: 0x00003C38
		public ConditionCopyNonLazyBinder FromResolve(object subIdentifier)
		{
			this.ProviderFunc = (DiContainer container) => new ResolveProvider(this.ContractType, container, subIdentifier, false, InjectSources.Any);
			return this;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00005A6C File Offset: 0x00003C6C
		public ConditionCopyNonLazyBinder FromNewComponentOn(GameObject gameObject)
		{
			BindingUtil.AssertIsValidGameObject(gameObject);
			BindingUtil.AssertIsComponent(this.ContractType);
			BindingUtil.AssertIsNotAbstract(this.ContractType);
			this.ProviderFunc = (DiContainer container) => new AddToExistingGameObjectComponentProvider(gameObject, container, this.ContractType, null, new List<TypeValuePair>());
			return this;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00005AC4 File Offset: 0x00003CC4
		public ConditionCopyNonLazyBinder FromNewComponentOn(Func<InjectContext, GameObject> gameObjectGetter)
		{
			BindingUtil.AssertIsComponent(this.ContractType);
			BindingUtil.AssertIsNotAbstract(this.ContractType);
			this.ProviderFunc = (DiContainer container) => new AddToExistingGameObjectComponentProviderGetter(gameObjectGetter, container, this.ContractType, null, new List<TypeValuePair>());
			return this;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00005B10 File Offset: 0x00003D10
		public NameTransformConditionCopyNonLazyBinder FromNewComponentOnNewGameObject()
		{
			BindingUtil.AssertIsComponent(this.ContractType);
			BindingUtil.AssertIsNotAbstract(this.ContractType);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			this.ProviderFunc = (DiContainer container) => new AddToNewGameObjectComponentProvider(container, this.ContractType, null, new List<TypeValuePair>(), gameObjectInfo);
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00005B70 File Offset: 0x00003D70
		public NameTransformConditionCopyNonLazyBinder FromNewComponentOnNewPrefab(global::UnityEngine.Object prefab)
		{
			BindingUtil.AssertIsValidPrefab(prefab);
			BindingUtil.AssertIsComponent(this.ContractType);
			BindingUtil.AssertIsNotAbstract(this.ContractType);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			this.ProviderFunc = (DiContainer container) => new InstantiateOnPrefabComponentProvider(this.ContractType, new PrefabInstantiator(container, gameObjectInfo, this.ContractType, new List<TypeValuePair>(), new PrefabProvider(prefab)));
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00005BE0 File Offset: 0x00003DE0
		public NameTransformConditionCopyNonLazyBinder FromComponentInNewPrefab(global::UnityEngine.Object prefab)
		{
			BindingUtil.AssertIsValidPrefab(prefab);
			BindingUtil.AssertIsInterfaceOrComponent(this.ContractType);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			this.ProviderFunc = (DiContainer container) => new GetFromPrefabComponentProvider(this.ContractType, new PrefabInstantiator(container, gameObjectInfo, this.ContractType, new List<TypeValuePair>(), new PrefabProvider(prefab)));
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00005C48 File Offset: 0x00003E48
		public NameTransformConditionCopyNonLazyBinder FromComponentInNewPrefabResource(string resourcePath)
		{
			BindingUtil.AssertIsValidResourcePath(resourcePath);
			BindingUtil.AssertIsInterfaceOrComponent(this.ContractType);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			this.ProviderFunc = (DiContainer container) => new GetFromPrefabComponentProvider(this.ContractType, new PrefabInstantiator(container, gameObjectInfo, this.ContractType, new List<TypeValuePair>(), new PrefabProviderResource(resourcePath)));
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00005CB0 File Offset: 0x00003EB0
		public NameTransformConditionCopyNonLazyBinder FromNewComponentOnNewPrefabResource(string resourcePath)
		{
			BindingUtil.AssertIsValidResourcePath(resourcePath);
			BindingUtil.AssertIsComponent(this.ContractType);
			BindingUtil.AssertIsNotAbstract(this.ContractType);
			GameObjectCreationParameters gameObjectInfo = new GameObjectCreationParameters();
			this.ProviderFunc = (DiContainer container) => new InstantiateOnPrefabComponentProvider(this.ContractType, new PrefabInstantiator(container, gameObjectInfo, this.ContractType, new List<TypeValuePair>(), new PrefabProviderResource(resourcePath)));
			return new NameTransformConditionCopyNonLazyBinder(base.BindInfo, gameObjectInfo);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00005D20 File Offset: 0x00003F20
		public ConditionCopyNonLazyBinder FromNewScriptableObjectResource(string resourcePath)
		{
			BindingUtil.AssertIsValidResourcePath(resourcePath);
			BindingUtil.AssertIsInterfaceOrScriptableObject(this.ContractType);
			this.ProviderFunc = (DiContainer container) => new ScriptableObjectResourceProvider(resourcePath, this.ContractType, container, null, new List<TypeValuePair>(), true);
			return this;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00005D6C File Offset: 0x00003F6C
		public ConditionCopyNonLazyBinder FromScriptableObjectResource(string resourcePath)
		{
			BindingUtil.AssertIsValidResourcePath(resourcePath);
			BindingUtil.AssertIsInterfaceOrScriptableObject(this.ContractType);
			this.ProviderFunc = (DiContainer container) => new ScriptableObjectResourceProvider(resourcePath, this.ContractType, container, null, new List<TypeValuePair>(), false);
			return this;
		}
	}
}
