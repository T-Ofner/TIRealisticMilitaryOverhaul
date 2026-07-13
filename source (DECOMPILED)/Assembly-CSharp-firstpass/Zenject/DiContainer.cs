using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using ModestTree.Util;
using UnityEngine;
using Zenject.Internal;

namespace Zenject
{
	// Token: 0x020000CA RID: 202
	public class DiContainer : IInstantiator
	{
		// Token: 0x06000462 RID: 1122 RVA: 0x0000BAC0 File Offset: 0x00009CC0
		public DiContainer(bool isValidating)
		{
			this._isValidating = isValidating;
			this._singletonMarkRegistry = new SingletonMarkRegistry();
			this._lazyInjector = new LazyInstanceInjector(this);
			this._singletonProviderCreator = new SingletonProviderCreator(this, this._singletonMarkRegistry);
			this.ShouldCheckForInstallWarning = true;
			this.InstallDefaultBindings();
			this.FlushBindings();
			Assert.That(this._currentBindings.IsEmpty<IBindingFinalizer>());
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0000BB74 File Offset: 0x00009D74
		private void InstallDefaultBindings()
		{
			this.Bind(new Type[]
			{
				typeof(DiContainer),
				typeof(IInstantiator)
			}).FromInstance(this);
			this.Bind(new Type[] { typeof(Lazy<>) }).FromMethodUntyped(new Func<InjectContext, object>(this.CreateLazyBinding)).Lazy();
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0000BBE0 File Offset: 0x00009DE0
		private object CreateLazyBinding(InjectContext context)
		{
			InjectContext injectContext = context.Clone();
			injectContext.MemberType = context.MemberType.GenericArguments().Single<Type>();
			object obj = Activator.CreateInstance(typeof(Lazy<>).MakeGenericType(new Type[] { injectContext.MemberType }), new object[] { this, injectContext });
			if (this._isValidating)
			{
				this._lateBindingsToValidate.Add((ILazy)obj);
			}
			return obj;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0000BC56 File Offset: 0x00009E56
		public DiContainer()
			: this(false)
		{
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0000BC60 File Offset: 0x00009E60
		public DiContainer(IEnumerable<DiContainer> parentContainers, bool isValidating)
			: this(isValidating)
		{
			this._parentContainers = parentContainers.ToList<DiContainer>();
			this._ancestorContainers = this.FlattenInheritanceChain();
			if (!this._parentContainers.IsEmpty<DiContainer>())
			{
				foreach (DiContainer diContainer in this._parentContainers)
				{
					diContainer.FlushBindings();
				}
				this.DefaultParent = this._parentContainers.First<DiContainer>().DefaultParent;
				foreach (IBindingFinalizer bindingFinalizer in this._parentContainers.SelectMany<DiContainer, IBindingFinalizer>((DiContainer x) => x._childBindings).Distinct<IBindingFinalizer>())
				{
					Assert.That(bindingFinalizer.CopyIntoAllSubContainers);
					this._currentBindings.Enqueue(bindingFinalizer);
				}
				this.FlushBindings();
			}
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0000BD70 File Offset: 0x00009F70
		public DiContainer(IEnumerable<DiContainer> parentContainers)
			: this(parentContainers, false)
		{
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x0000BD7A File Offset: 0x00009F7A
		private Context Context
		{
			get
			{
				if (this._context == null)
				{
					this._context = this.Resolve<Context>();
					Assert.IsNotNull(this._context);
				}
				return this._context;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x0000BDA7 File Offset: 0x00009FA7
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x0000BDAF File Offset: 0x00009FAF
		public bool ShouldCheckForInstallWarning { get; set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x0000BDB8 File Offset: 0x00009FB8
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x0000BDC0 File Offset: 0x00009FC0
		public bool AssertOnNewGameObjects { get; set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x0000BDC9 File Offset: 0x00009FC9
		internal SingletonMarkRegistry SingletonMarkRegistry
		{
			get
			{
				return this._singletonMarkRegistry;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x0000BDD1 File Offset: 0x00009FD1
		internal SingletonProviderCreator SingletonProviderCreator
		{
			get
			{
				return this._singletonProviderCreator;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x0000BDD9 File Offset: 0x00009FD9
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x0000BDE1 File Offset: 0x00009FE1
		public Transform DefaultParent { get; set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x0000BDEA File Offset: 0x00009FEA
		public IEnumerable<DiContainer> ParentContainers
		{
			get
			{
				return this._parentContainers;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x0000BDF2 File Offset: 0x00009FF2
		public bool ChecksForCircularDependencies
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x0000BDF5 File Offset: 0x00009FF5
		public bool IsValidating
		{
			get
			{
				return this._isValidating;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0000BDFD File Offset: 0x00009FFD
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x0000BE05 File Offset: 0x0000A005
		public bool IsInstalling
		{
			get
			{
				return this._isInstalling;
			}
			set
			{
				this._isInstalling = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x0000BE0E File Offset: 0x0000A00E
		public IEnumerable<BindingId> AllContracts
		{
			get
			{
				this.FlushBindings();
				return this._providers.Keys;
			}
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0000BE24 File Offset: 0x0000A024
		public void ResolveDependencyRoots()
		{
			this.FlushBindings();
			foreach (KeyValuePair<BindingId, List<DiContainer.ProviderInfo>> keyValuePair in this._providers)
			{
				foreach (DiContainer.ProviderInfo providerInfo in keyValuePair.Value)
				{
					if (providerInfo.NonLazy)
					{
						InjectContext injectContext = new InjectContext(this, keyValuePair.Key.Type, keyValuePair.Key.Identifier);
						injectContext.SourceType = InjectSources.Local;
						injectContext.Optional = true;
						Assert.That(this.SafeGetInstances(new DiContainer.ProviderPair(providerInfo, this), injectContext).Any<object>());
					}
				}
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0000BF0C File Offset: 0x0000A10C
		public void ValidateValidatables()
		{
			Assert.That(this.IsValidating);
			Assert.That(Application.isEditor);
			foreach (KeyValuePair<BindingId, List<DiContainer.ProviderInfo>> keyValuePair in this._providers.ToList<KeyValuePair<BindingId, List<DiContainer.ProviderInfo>>>())
			{
				BindingId key = keyValuePair.Key;
				List<DiContainer.ProviderInfo> value = keyValuePair.Value;
				InjectContext injectContext = new InjectContext(this, key.Type, key.Identifier);
				List<DiContainer.ProviderInfo> list;
				if (key.Type.DerivesFrom<IValidatable>())
				{
					list = value;
				}
				else
				{
					list = value.Where<DiContainer.ProviderInfo>((DiContainer.ProviderInfo x) => x.Provider.GetInstanceType(injectContext).DerivesFrom<IValidatable>()).ToList<DiContainer.ProviderInfo>();
				}
				foreach (DiContainer.ProviderInfo providerInfo in list)
				{
					IValidatable validatable = providerInfo.Provider.GetInstance(injectContext) as IValidatable;
					if (validatable != null)
					{
						validatable.Validate();
					}
				}
			}
			foreach (ILazy lazy in this._lateBindingsToValidate)
			{
				lazy.Validate();
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0000C070 File Offset: 0x0000A270
		public DiContainer CreateSubContainer()
		{
			return this.CreateSubContainer(this._isValidating);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0000C07E File Offset: 0x0000A27E
		public void QueueForInject(object instance)
		{
			this._lazyInjector.AddInstance(instance);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0000C08C File Offset: 0x0000A28C
		public void FlushInjectQueue()
		{
			this._lazyInjector.LazyInjectAll();
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0000C099 File Offset: 0x0000A299
		public T LazyInject<T>(T instance)
		{
			this._lazyInjector.LazyInject(instance);
			return instance;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0000C0AD File Offset: 0x0000A2AD
		private DiContainer CreateSubContainer(bool isValidating)
		{
			return new DiContainer(new DiContainer[] { this }, isValidating);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0000C0C0 File Offset: 0x0000A2C0
		public void RegisterProvider(BindingId bindingId, BindingCondition condition, IProvider provider, bool nonLazy)
		{
			DiContainer.ProviderInfo providerInfo = new DiContainer.ProviderInfo(provider, condition, nonLazy);
			if (this._providers.ContainsKey(bindingId))
			{
				this._providers[bindingId].Add(providerInfo);
				return;
			}
			this._providers.Add(bindingId, new List<DiContainer.ProviderInfo> { providerInfo });
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0000C110 File Offset: 0x0000A310
		internal List<IProvider> GetAllProviderMatches(InjectContext context)
		{
			Assert.IsNotNull(context);
			return (from x in this.GetProviderMatchesInternal(context)
				select x.ProviderInfo.Provider).ToList<IProvider>();
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0000C148 File Offset: 0x0000A348
		private IEnumerable<DiContainer.ProviderPair> GetProviderMatchesInternal(InjectContext context)
		{
			Assert.IsNotNull(context);
			return from x in this.GetProvidersForContract(context.GetBindingId(), context.SourceType)
				where x.ProviderInfo.Condition == null || x.ProviderInfo.Condition(context)
				select x;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0000C19A File Offset: 0x0000A39A
		private IEnumerable<DiContainer> GetAllContainersToLookup(InjectSources sourceType)
		{
			switch (sourceType)
			{
			case InjectSources.Any:
			{
				yield return this;
				foreach (DiContainer diContainer in this._ancestorContainers)
				{
					yield return diContainer;
				}
				List<DiContainer>.Enumerator enumerator = default(List<DiContainer>.Enumerator);
				break;
			}
			case InjectSources.Local:
				yield return this;
				break;
			case InjectSources.Parent:
			{
				foreach (DiContainer diContainer2 in this._parentContainers)
				{
					yield return diContainer2;
				}
				List<DiContainer>.Enumerator enumerator = default(List<DiContainer>.Enumerator);
				break;
			}
			case InjectSources.AnyParent:
			{
				foreach (DiContainer diContainer3 in this._ancestorContainers)
				{
					yield return diContainer3;
				}
				List<DiContainer>.Enumerator enumerator = default(List<DiContainer>.Enumerator);
				break;
			}
			default:
				throw Assert.CreateException();
			}
			yield break;
			yield break;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0000C1B4 File Offset: 0x0000A3B4
		private List<DiContainer> FlattenInheritanceChain()
		{
			List<DiContainer> list = new List<DiContainer>();
			Queue<DiContainer> queue = new Queue<DiContainer>();
			queue.Enqueue(this);
			while (queue.Count > 0)
			{
				foreach (DiContainer diContainer in queue.Dequeue().ParentContainers)
				{
					if (!list.Contains(diContainer))
					{
						list.Add(diContainer);
						queue.Enqueue(diContainer);
					}
				}
			}
			return list;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0000C238 File Offset: 0x0000A438
		private IEnumerable<DiContainer.ProviderPair> GetLocalProviderPairs(BindingId bindingId)
		{
			return from x in this.GetLocalProviders(bindingId)
				select new DiContainer.ProviderPair(x, this);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0000C254 File Offset: 0x0000A454
		private IEnumerable<DiContainer.ProviderPair> GetProvidersForContract(BindingId bindingId, InjectSources sourceType)
		{
			IEnumerable<DiContainer> allContainersToLookup = this.GetAllContainersToLookup(sourceType);
			foreach (DiContainer diContainer in allContainersToLookup)
			{
				diContainer.FlushBindings();
			}
			return allContainersToLookup.SelectMany<DiContainer, DiContainer.ProviderPair>((DiContainer x) => x.GetLocalProviderPairs(bindingId));
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0000C2C0 File Offset: 0x0000A4C0
		private List<DiContainer.ProviderInfo> GetLocalProviders(BindingId bindingId)
		{
			List<DiContainer.ProviderInfo> list;
			if (this._providers.TryGetValue(bindingId, out list))
			{
				return list;
			}
			if (bindingId.Type.IsGenericType() && this._providers.TryGetValue(new BindingId(bindingId.Type.GetGenericTypeDefinition(), bindingId.Identifier), out list))
			{
				return list;
			}
			return new List<DiContainer.ProviderInfo>();
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0000C318 File Offset: 0x0000A518
		public void Install<TInstaller>() where TInstaller : Installer
		{
			this.Instantiate<TInstaller>().InstallBindings();
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0000C32A File Offset: 0x0000A52A
		public void Install<TInstaller>(object[] extraArgs) where TInstaller : Installer
		{
			this.Instantiate<TInstaller>(extraArgs).InstallBindings();
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0000C340 File Offset: 0x0000A540
		public IList ResolveAll(InjectContext context)
		{
			Assert.IsNotNull(context);
			this.FlushBindings();
			this.CheckForInstallWarning(context);
			List<DiContainer.ProviderPair> list = this.GetProviderMatchesInternal(context).ToList<DiContainer.ProviderPair>();
			if (list.Any<DiContainer.ProviderPair>())
			{
				object[] array = list.SelectMany<DiContainer.ProviderPair, object>((DiContainer.ProviderPair x) => this.SafeGetInstances(x, context)).ToArray<object>();
				if (array.Length == 0 && !context.Optional)
				{
					throw Assert.CreateException("Could not find required dependency with type '{0}'.  Found providers but they returned zero results!", new object[] { context.MemberType });
				}
				if (this.IsValidating)
				{
					array = array.Select<object, object>(delegate(object x)
					{
						if (!(x is ValidationMarker))
						{
							return x;
						}
						return context.MemberType.GetDefaultValue();
					}).ToArray<object>();
				}
				return ReflectionUtil.CreateGenericList(context.MemberType, array);
			}
			else
			{
				if (!context.Optional)
				{
					throw Assert.CreateException("Could not find required dependency with type '{0}' \nObject graph:\n {1}", new object[]
					{
						context.MemberType,
						context.GetObjectGraphString()
					});
				}
				return ReflectionUtil.CreateGenericList(context.MemberType, new object[0]);
			}
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0000C462 File Offset: 0x0000A662
		private void CheckForInstallWarning(InjectContext context)
		{
			if (!this.ShouldCheckForInstallWarning)
			{
				return;
			}
			Assert.IsNotNull(context);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0000C473 File Offset: 0x0000A673
		public Type ResolveType<T>()
		{
			return this.ResolveType(typeof(T));
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0000C485 File Offset: 0x0000A685
		public Type ResolveType(Type type)
		{
			return this.ResolveType(new InjectContext(this, type, null));
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0000C498 File Offset: 0x0000A698
		public Type ResolveType(InjectContext context)
		{
			Assert.IsNotNull(context);
			this.FlushBindings();
			DiContainer.ProviderPair providerPair;
			DiContainer.ProviderLookupResult providerLookupResult = this.TryGetUniqueProvider(context, out providerPair);
			if (providerLookupResult == DiContainer.ProviderLookupResult.Multiple)
			{
				throw Assert.CreateException("Found multiple matches when only one was expected for type '{0}'{1}. \nObject graph:\n {2}", new object[]
				{
					context.MemberType,
					(context.ObjectType == null) ? "" : " while building object with type '{0}'".Fmt(new object[] { context.ObjectType }),
					context.GetObjectGraphString()
				});
			}
			if (providerLookupResult != DiContainer.ProviderLookupResult.Success)
			{
				throw Assert.CreateException("Unable to resolve type '{0}'{1}. \nObject graph:\n{2}", new object[]
				{
					context.MemberType.ToString() + ((context.Identifier == null) ? "" : " with ID '{0}'".Fmt(new object[] { context.Identifier.ToString() })),
					(context.ObjectType == null) ? "" : " while building object with type '{0}'".Fmt(new object[] { context.ObjectType }),
					context.GetObjectGraphString()
				});
			}
			Assert.IsNotNull(providerPair);
			return providerPair.ProviderInfo.Provider.GetInstanceType(context);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0000C5BB File Offset: 0x0000A7BB
		public List<Type> ResolveTypeAll(Type type)
		{
			return this.ResolveTypeAll(type, null);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0000C5C5 File Offset: 0x0000A7C5
		public List<Type> ResolveTypeAll(Type type, object identifier)
		{
			return this.ResolveTypeAll(new InjectContext(this, type, identifier));
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0000C5D8 File Offset: 0x0000A7D8
		public List<Type> ResolveTypeAll(InjectContext context)
		{
			Assert.IsNotNull(context);
			this.FlushBindings();
			List<DiContainer.ProviderPair> list = this.GetProviderMatchesInternal(context).ToList<DiContainer.ProviderPair>();
			if (list.Count > 0)
			{
				return (from x in list
					select x.ProviderInfo.Provider.GetInstanceType(context) into x
					where x != null
					select x).ToList<Type>();
			}
			return new List<Type>();
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0000C660 File Offset: 0x0000A860
		private DiContainer.ProviderLookupResult TryGetUniqueProvider(InjectContext context, out DiContainer.ProviderPair providerPair)
		{
			Assert.IsNotNull(context);
			List<DiContainer.ProviderPair> list = this.GetProviderMatchesInternal(context).ToList<DiContainer.ProviderPair>();
			if (list.IsEmpty<DiContainer.ProviderPair>())
			{
				providerPair = null;
				return DiContainer.ProviderLookupResult.None;
			}
			if (list.Count > 1)
			{
				List<<>f__AnonymousType0<DiContainer.ProviderPair, int>> sortedProviders = (from x in list
					select new
					{
						Pair = x,
						Distance = this.GetContainerHeirarchyDistance(x.Container)
					} into x
					orderby x.Distance
					select x).ToList();
				sortedProviders.RemoveAll(x => x.Distance != sortedProviders[0].Distance);
				if (sortedProviders.Count == 1)
				{
					providerPair = sortedProviders[0].Pair;
				}
				else
				{
					providerPair = (from x in sortedProviders
						where x.Pair.ProviderInfo.Condition != null
						select x.Pair).OnlyOrDefault<DiContainer.ProviderPair>();
					if (providerPair == null)
					{
						return DiContainer.ProviderLookupResult.Multiple;
					}
				}
			}
			else
			{
				providerPair = list.Single<DiContainer.ProviderPair>();
			}
			Assert.IsNotNull(providerPair);
			return DiContainer.ProviderLookupResult.Success;
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0000C788 File Offset: 0x0000A988
		public object Resolve(InjectContext context)
		{
			Assert.IsNotNull(context);
			this.FlushBindings();
			this.CheckForInstallWarning(context);
			InjectContext injectContext = context;
			if (context.MemberType.IsGenericType() && context.MemberType.GetGenericTypeDefinition() == typeof(Lazy<>))
			{
				injectContext = context.Clone();
				injectContext.Identifier = null;
				injectContext.SourceType = InjectSources.Local;
				injectContext.Optional = false;
			}
			DiContainer.ProviderPair providerPair;
			DiContainer.ProviderLookupResult providerLookupResult = this.TryGetUniqueProvider(injectContext, out providerPair);
			if (providerLookupResult == DiContainer.ProviderLookupResult.Multiple)
			{
				throw Assert.CreateException("Found multiple matches when only one was expected for type '{0}'{1}. \nObject graph:\n {2}", new object[]
				{
					context.MemberType,
					(context.ObjectType == null) ? "" : " while building object with type '{0}'".Fmt(new object[] { context.ObjectType }),
					context.GetObjectGraphString()
				});
			}
			if (providerLookupResult == DiContainer.ProviderLookupResult.None)
			{
				if (ReflectionUtil.IsGenericList(context.MemberType))
				{
					Type type = context.MemberType.GenericArguments().Single<Type>();
					InjectContext injectContext2 = context.Clone();
					injectContext2.MemberType = type;
					injectContext2.Optional = true;
					return this.ResolveAll(injectContext2);
				}
				if (context.Optional)
				{
					return context.FallBackValue;
				}
				throw Assert.CreateException("Unable to resolve type '{0}'{1}. \nObject graph:\n{2}", new object[]
				{
					context.MemberType.ToString() + ((context.Identifier == null) ? "" : " with ID '{0}'".Fmt(new object[] { context.Identifier.ToString() })),
					(context.ObjectType == null) ? "" : " while building object with type '{0}'".Fmt(new object[] { context.ObjectType }),
					context.GetObjectGraphString()
				});
			}
			else
			{
				Assert.That(providerLookupResult == DiContainer.ProviderLookupResult.Success);
				Assert.IsNotNull(providerPair);
				IEnumerable<object> enumerable = this.SafeGetInstances(providerPair, context);
				if (enumerable.IsEmpty<object>())
				{
					if (context.Optional)
					{
						return context.FallBackValue;
					}
					throw Assert.CreateException("Provider returned zero instances when one was expected!  While resolving type '{0}'{1}. \nObject graph:\n{2}", new object[]
					{
						context.MemberType.ToString() + ((context.Identifier == null) ? "" : " with ID '{0}'".Fmt(new object[] { context.Identifier.ToString() })),
						(context.ObjectType == null) ? "" : " while building object with type '{0}'".Fmt(new object[] { context.ObjectType }),
						context.GetObjectGraphString()
					});
				}
				else
				{
					if (enumerable.Count<object>() > 1)
					{
						throw Assert.CreateException("Provider returned multiple instances when only one was expected!  While resolving type '{0}'{1}. \nObject graph:\n{2}", new object[]
						{
							context.MemberType.ToString() + ((context.Identifier == null) ? "" : " with ID '{0}'".Fmt(new object[] { context.Identifier.ToString() })),
							(context.ObjectType == null) ? "" : " while building object with type '{0}'".Fmt(new object[] { context.ObjectType }),
							context.GetObjectGraphString()
						});
					}
					return enumerable.First<object>();
				}
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0000CA90 File Offset: 0x0000AC90
		private IEnumerable<object> SafeGetInstances(DiContainer.ProviderPair providerPair, InjectContext context)
		{
			Assert.IsNotNull(context);
			IProvider provider = providerPair.ProviderInfo.Provider;
			if (this.ChecksForCircularDependencies)
			{
				DiContainer.LookupId lookupId = new DiContainer.LookupId(provider, context.GetBindingId());
				DiContainer container = providerPair.Container;
				if (container._resolvesInProgress.Where<DiContainer.LookupId>((DiContainer.LookupId x) => x.Equals(lookupId)).Count<DiContainer.LookupId>() > 1)
				{
					throw Assert.CreateException("Circular dependency detected! \nObject graph:\n {0}", new object[] { context.GetObjectGraphString() });
				}
				container._resolvesInProgress.Push(lookupId);
				try
				{
					return provider.GetAllInstances(context);
				}
				finally
				{
					Assert.That(container._resolvesInProgress.Peek().Equals(lookupId));
					container._resolvesInProgress.Pop();
				}
			}
			return provider.GetAllInstances(context);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0000CB80 File Offset: 0x0000AD80
		private int GetContainerHeirarchyDistance(DiContainer container)
		{
			return this.GetContainerHeirarchyDistance(container, 0).Value;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0000CBA0 File Offset: 0x0000ADA0
		private int? GetContainerHeirarchyDistance(DiContainer container, int depth)
		{
			if (container == this)
			{
				return new int?(depth);
			}
			int? num = null;
			foreach (DiContainer diContainer in this._parentContainers)
			{
				int? containerHeirarchyDistance = diContainer.GetContainerHeirarchyDistance(container, depth + 1);
				if (containerHeirarchyDistance != null && (num == null || containerHeirarchyDistance.Value < num.Value))
				{
					num = containerHeirarchyDistance;
				}
			}
			return num;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0000CC30 File Offset: 0x0000AE30
		public IEnumerable<Type> GetDependencyContracts<TContract>()
		{
			return this.GetDependencyContracts(typeof(TContract));
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0000CC42 File Offset: 0x0000AE42
		public IEnumerable<Type> GetDependencyContracts(Type contract)
		{
			this.FlushBindings();
			foreach (InjectableInfo injectableInfo in TypeAnalyzer.GetInfo(contract).AllInjectables)
			{
				yield return injectableInfo.MemberType;
			}
			IEnumerator<InjectableInfo> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0000CC59 File Offset: 0x0000AE59
		public static bool CanCreateOrInjectDuringValidation(Type type)
		{
			return type.DerivesFrom<IInstaller>() || type.DerivesFrom<IValidatable>() || type.DerivesFrom<Context>() || type.HasAttribute<ZenjectAllowDuringValidationAttribute>();
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0000CC7C File Offset: 0x0000AE7C
		private object InstantiateInternal(Type concreteType, bool autoInject, InjectArgs args)
		{
			Assert.That(!concreteType.DerivesFrom<Component>(), "Error occurred while instantiating object of type '{0}'. Instantiator should not be used to create new mono behaviours.  Must use InstantiatePrefabForComponent, InstantiatePrefab, or InstantiateComponent.", concreteType);
			Assert.That(!concreteType.IsAbstract(), "Expected type '{0}' to be non-abstract", concreteType);
			this.FlushBindings();
			this.CheckForInstallWarning(args.Context);
			ZenjectTypeInfo info = TypeAnalyzer.GetInfo(concreteType);
			object obj;
			if (concreteType.DerivesFrom<ScriptableObject>())
			{
				Assert.That(info.ConstructorInjectables.IsEmpty<InjectableInfo>(), "Found constructor parameters on ScriptableObject type '{0}'.  This is not allowed.  Use an [Inject] method or fields instead.");
				if (!this.IsValidating || DiContainer.CanCreateOrInjectDuringValidation(concreteType))
				{
					obj = ScriptableObject.CreateInstance(concreteType);
				}
				else
				{
					obj = new ValidationMarker(concreteType);
				}
			}
			else
			{
				Assert.IsNotNull(info.InjectConstructor, "More than one (or zero) constructors found for type '{0}' when creating dependencies.  Use one [Inject] attribute to specify which to use.", concreteType);
				List<object> list = new List<object>();
				foreach (InjectableInfo injectableInfo in info.ConstructorInjectables)
				{
					object obj2;
					if (!InjectUtil.PopValueWithType(args.ExtraArgs, injectableInfo.MemberType, out obj2))
					{
						obj2 = this.Resolve(injectableInfo.CreateInjectContext(this, args.Context, null, args.ConcreteIdentifier));
					}
					if (obj2 is ValidationMarker)
					{
						Assert.That(this.IsValidating);
						list.Add(injectableInfo.MemberType.GetDefaultValue());
					}
					else
					{
						list.Add(obj2);
					}
				}
				if (!this.IsValidating || DiContainer.CanCreateOrInjectDuringValidation(concreteType))
				{
					try
					{
						obj = info.InjectConstructor.Invoke(list.ToArray());
						goto IL_016B;
					}
					catch (Exception ex)
					{
						throw Assert.CreateException(ex, "Error occurred while instantiating object with type '{0}'", new object[] { concreteType });
					}
				}
				obj = new ValidationMarker(concreteType);
			}
			IL_016B:
			if (autoInject)
			{
				this.InjectExplicit(obj, concreteType, args);
				if (!args.ExtraArgs.IsEmpty<TypeValuePair>())
				{
					string text = "Passed unnecessary parameters when injecting into type '{0}'. \nExtra Parameters: {1}\nObject graph:\n{2}";
					object[] array = new object[3];
					array[0] = obj.GetType();
					array[1] = string.Join(",", args.ExtraArgs.Select<TypeValuePair, string>((TypeValuePair x) => x.Type.Name()).ToArray<string>());
					array[2] = args.Context.GetObjectGraphString();
					throw Assert.CreateException(text, array);
				}
			}
			return obj;
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0000CE90 File Offset: 0x0000B090
		public void InjectExplicit(object injectable, List<TypeValuePair> extraArgs)
		{
			Type type;
			if (injectable is ValidationMarker)
			{
				type = ((ValidationMarker)injectable).MarkedType;
			}
			else
			{
				type = injectable.GetType();
			}
			this.InjectExplicit(injectable, type, new InjectArgs
			{
				ExtraArgs = extraArgs,
				Context = new InjectContext(this, type, null),
				ConcreteIdentifier = null
			});
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0000CEE4 File Offset: 0x0000B0E4
		public void InjectExplicit(object injectable, Type injectableType, InjectArgs args)
		{
			if (this.IsValidating)
			{
				ValidationMarker validationMarker = injectable as ValidationMarker;
				if (validationMarker != null && validationMarker.InstantiateFailed)
				{
					return;
				}
				try
				{
					this.InjectExplicitInternal(injectable, injectableType, args);
					return;
				}
				catch (Exception ex)
				{
					Log.ErrorException(ex);
					return;
				}
			}
			this.InjectExplicitInternal(injectable, injectableType, args);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0000CF38 File Offset: 0x0000B138
		private void InjectExplicitInternal(object injectable, Type injectableType, InjectArgs args)
		{
			Assert.That(injectable != null);
			bool flag = this.IsValidating && !DiContainer.CanCreateOrInjectDuringValidation(injectableType);
			if (!flag)
			{
				Assert.IsEqual(injectable.GetType(), injectableType);
			}
			Assert.That(injectableType != typeof(GameObject), "Use InjectGameObject to Inject game objects instead of Inject method");
			this.FlushBindings();
			this.CheckForInstallWarning(args.Context);
			ZenjectTypeInfo info = TypeAnalyzer.GetInfo(injectableType);
			foreach (InjectableInfo injectableInfo in info.FieldInjectables.Concat<InjectableInfo>(info.PropertyInjectables))
			{
				object obj;
				if (InjectUtil.PopValueWithType(args.ExtraArgs, injectableInfo.MemberType, out obj))
				{
					if (!flag)
					{
						if (obj is ValidationMarker)
						{
							Assert.That(this.IsValidating);
						}
						else
						{
							injectableInfo.Setter(injectable, obj);
						}
					}
				}
				else
				{
					obj = this.Resolve(injectableInfo.CreateInjectContext(this, args.Context, injectable, args.ConcreteIdentifier));
					if ((!injectableInfo.Optional || obj != null) && !flag)
					{
						if (obj is ValidationMarker)
						{
							Assert.That(this.IsValidating);
						}
						else
						{
							injectableInfo.Setter(injectable, obj);
						}
					}
				}
			}
			foreach (PostInjectableInfo postInjectableInfo in info.PostInjectMethods)
			{
				List<object> list = new List<object>();
				foreach (InjectableInfo injectableInfo2 in postInjectableInfo.InjectableInfo)
				{
					object obj2;
					if (!InjectUtil.PopValueWithType(args.ExtraArgs, injectableInfo2.MemberType, out obj2))
					{
						obj2 = this.Resolve(injectableInfo2.CreateInjectContext(this, args.Context, injectable, args.ConcreteIdentifier));
					}
					if (obj2 is ValidationMarker)
					{
						Assert.That(this.IsValidating);
						list.Add(injectableInfo2.MemberType.GetDefaultValue());
					}
					else
					{
						list.Add(obj2);
					}
				}
				if (!flag)
				{
					if (postInjectableInfo.MethodInfo.ReturnType == typeof(IEnumerator))
					{
						this.StartCoroutine(injectable, postInjectableInfo, list);
					}
					else
					{
						postInjectableInfo.MethodInfo.Invoke(injectable, list.ToArray());
					}
				}
			}
			if (!args.ExtraArgs.IsEmpty<TypeValuePair>())
			{
				string text = "Passed unnecessary parameters when injecting into type '{0}'. \nExtra Parameters: {1}\nObject graph:\n{2}";
				object[] array = new object[3];
				array[0] = injectableType;
				array[1] = string.Join(",", args.ExtraArgs.Select<TypeValuePair, string>((TypeValuePair x) => x.Type.Name()).ToArray<string>());
				array[2] = args.Context.GetObjectGraphString();
				throw Assert.CreateException(text, array);
			}
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0000D210 File Offset: 0x0000B410
		private void StartCoroutine(object injectable, PostInjectableInfo method, List<object> paramValues)
		{
			MonoBehaviour monoBehaviour = injectable as MonoBehaviour;
			if (monoBehaviour == null)
			{
				monoBehaviour = this.TryResolve<Context>();
			}
			if (monoBehaviour == null)
			{
				throw Assert.CreateException("Unable to find a suitable MonoBehaviour to start the '{0}.{1}' coroutine on.", new object[]
				{
					method.MethodInfo.DeclaringType,
					method.MethodInfo.Name
				});
			}
			IEnumerator enumerator = method.MethodInfo.Invoke(injectable, paramValues.ToArray()) as IEnumerator;
			monoBehaviour.StartCoroutine(enumerator);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0000D28C File Offset: 0x0000B48C
		internal GameObject CreateAndParentPrefabResource(string resourcePath, GameObjectCreationParameters gameObjectBindInfo, InjectContext context, out bool shouldMakeActive)
		{
			GameObject gameObject = (GameObject)Resources.Load(resourcePath);
			Assert.IsNotNull(gameObject, "Could not find prefab at resource location '{0}'".Fmt(new object[] { resourcePath }));
			return this.CreateAndParentPrefab(gameObject, gameObjectBindInfo, context, out shouldMakeActive);
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0000D2CA File Offset: 0x0000B4CA
		private GameObject GetPrefabAsGameObject(global::UnityEngine.Object prefab)
		{
			if (prefab is GameObject)
			{
				return (GameObject)prefab;
			}
			Assert.That(prefab is Component, "Invalid type given for prefab. Given object name: '{0}'", prefab.name);
			return ((Component)prefab).gameObject;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0000D300 File Offset: 0x0000B500
		internal GameObject CreateAndParentPrefab(global::UnityEngine.Object prefab, GameObjectCreationParameters gameObjectBindInfo, InjectContext context, out bool shouldMakeActive)
		{
			Assert.That(prefab != null, "Null prefab found when instantiating game object");
			Assert.That(!this.AssertOnNewGameObjects, "Given DiContainer does not support creating new game objects");
			this.FlushBindings();
			GameObject prefabAsGameObject = this.GetPrefabAsGameObject(prefab);
			bool activeSelf = prefabAsGameObject.activeSelf;
			if (activeSelf)
			{
				prefabAsGameObject.SetActive(false);
			}
			shouldMakeActive = activeSelf;
			GameObject gameObject2;
			try
			{
				Transform transformGroup = this.GetTransformGroup(gameObjectBindInfo, context);
				GameObject gameObject;
				if (gameObjectBindInfo.Position != null && gameObjectBindInfo.Rotation != null)
				{
					gameObject = global::UnityEngine.Object.Instantiate<GameObject>(prefabAsGameObject, gameObjectBindInfo.Position.Value, gameObjectBindInfo.Rotation.Value, transformGroup);
				}
				else if (gameObjectBindInfo.Position != null)
				{
					gameObject = global::UnityEngine.Object.Instantiate<GameObject>(prefabAsGameObject, gameObjectBindInfo.Position.Value, prefabAsGameObject.transform.rotation, transformGroup);
				}
				else if (gameObjectBindInfo.Rotation != null)
				{
					gameObject = global::UnityEngine.Object.Instantiate<GameObject>(prefabAsGameObject, prefabAsGameObject.transform.position, gameObjectBindInfo.Rotation.Value, transformGroup);
				}
				else
				{
					gameObject = global::UnityEngine.Object.Instantiate<GameObject>(prefabAsGameObject, transformGroup);
				}
				if (transformGroup == null)
				{
					gameObject.transform.SetParent(this.Context.transform, false);
					gameObject.transform.SetParent(null, false);
				}
				if (gameObjectBindInfo.Name != null)
				{
					gameObject.name = gameObjectBindInfo.Name;
				}
				gameObject2 = gameObject;
			}
			finally
			{
				if (activeSelf)
				{
					prefabAsGameObject.SetActive(true);
				}
			}
			return gameObject2;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0000D488 File Offset: 0x0000B688
		public GameObject CreateEmptyGameObject(string name)
		{
			return this.CreateEmptyGameObject(new GameObjectCreationParameters
			{
				Name = name
			}, null);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0000D4A0 File Offset: 0x0000B6A0
		public GameObject CreateEmptyGameObject(GameObjectCreationParameters gameObjectBindInfo, InjectContext context)
		{
			Assert.That(!this.AssertOnNewGameObjects, "Given DiContainer does not support creating new game objects");
			this.FlushBindings();
			GameObject gameObject = new GameObject(gameObjectBindInfo.Name ?? "GameObject");
			Transform transformGroup = this.GetTransformGroup(gameObjectBindInfo, context);
			if (transformGroup == null)
			{
				gameObject.transform.SetParent(this.Context.transform, false);
				gameObject.transform.SetParent(null, false);
			}
			else
			{
				gameObject.transform.SetParent(transformGroup, false);
			}
			return gameObject;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0000D524 File Offset: 0x0000B724
		private Transform GetTransformGroup(GameObjectCreationParameters gameObjectBindInfo, InjectContext context)
		{
			Assert.That(!this.AssertOnNewGameObjects, "Given DiContainer does not support creating new game objects");
			if (gameObjectBindInfo.ParentTransform != null)
			{
				Assert.IsNull(gameObjectBindInfo.GroupName);
				Assert.IsNull(gameObjectBindInfo.ParentTransformGetter);
				return gameObjectBindInfo.ParentTransform;
			}
			if (gameObjectBindInfo.ParentTransformGetter != null)
			{
				Assert.IsNull(gameObjectBindInfo.GroupName);
				if (context == null)
				{
					context = new InjectContext
					{
						Container = this
					};
				}
				return gameObjectBindInfo.ParentTransformGetter(context);
			}
			string groupName = gameObjectBindInfo.GroupName;
			if (this.DefaultParent == null)
			{
				if (groupName == null)
				{
					return null;
				}
				return (GameObject.Find("/" + groupName) ?? this.CreateTransformGroup(groupName)).transform;
			}
			else
			{
				if (groupName == null)
				{
					return this.DefaultParent;
				}
				foreach (object obj in this.DefaultParent)
				{
					Transform transform = (Transform)obj;
					if (transform.name == groupName)
					{
						return transform;
					}
				}
				Transform transform2 = new GameObject(groupName).transform;
				transform2.SetParent(this.DefaultParent, false);
				return transform2;
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0000D65C File Offset: 0x0000B85C
		private GameObject CreateTransformGroup(string groupName)
		{
			GameObject gameObject = new GameObject(groupName);
			gameObject.transform.SetParent(this.Context.transform, false);
			gameObject.transform.SetParent(null, false);
			return gameObject;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0000D688 File Offset: 0x0000B888
		public T Instantiate<T>()
		{
			return this.Instantiate<T>(new object[0]);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0000D698 File Offset: 0x0000B898
		public T Instantiate<T>(IEnumerable<object> extraArgs)
		{
			object obj = this.Instantiate(typeof(T), extraArgs);
			if (this.IsValidating && !(obj is T))
			{
				Assert.That(obj is ValidationMarker);
				return default(T);
			}
			return (T)((object)obj);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0000D6E5 File Offset: 0x0000B8E5
		public object Instantiate(Type concreteType)
		{
			return this.Instantiate(concreteType, new object[0]);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0000D6F4 File Offset: 0x0000B8F4
		public object Instantiate(Type concreteType, IEnumerable<object> extraArgs)
		{
			Assert.That(!extraArgs.ContainsItem(null), "Null value given to factory constructor arguments when instantiating object with type '{0}'. In order to use null use InstantiateExplicit", concreteType);
			return this.InstantiateExplicit(concreteType, InjectUtil.CreateArgList(extraArgs));
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0000D718 File Offset: 0x0000B918
		public TContract InstantiateComponent<TContract>(GameObject gameObject) where TContract : Component
		{
			return this.InstantiateComponent<TContract>(gameObject, new object[0]);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0000D727 File Offset: 0x0000B927
		public TContract InstantiateComponent<TContract>(GameObject gameObject, IEnumerable<object> extraArgs) where TContract : Component
		{
			return (TContract)((object)this.InstantiateComponent(typeof(TContract), gameObject, extraArgs));
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0000D740 File Offset: 0x0000B940
		public Component InstantiateComponent(Type componentType, GameObject gameObject)
		{
			return this.InstantiateComponent(componentType, gameObject, new object[0]);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0000D750 File Offset: 0x0000B950
		public Component InstantiateComponent(Type componentType, GameObject gameObject, IEnumerable<object> extraArgs)
		{
			return this.InstantiateComponentExplicit(componentType, gameObject, InjectUtil.CreateArgList(extraArgs));
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0000D760 File Offset: 0x0000B960
		public T InstantiateComponentOnNewGameObject<T>() where T : Component
		{
			return this.InstantiateComponentOnNewGameObject<T>(typeof(T).Name);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0000D777 File Offset: 0x0000B977
		public T InstantiateComponentOnNewGameObject<T>(IEnumerable<object> extraArgs) where T : Component
		{
			return this.InstantiateComponentOnNewGameObject<T>(typeof(T).Name, extraArgs);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0000D78F File Offset: 0x0000B98F
		public T InstantiateComponentOnNewGameObject<T>(string gameObjectName) where T : Component
		{
			return this.InstantiateComponentOnNewGameObject<T>(gameObjectName, new object[0]);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0000D79E File Offset: 0x0000B99E
		public T InstantiateComponentOnNewGameObject<T>(string gameObjectName, IEnumerable<object> extraArgs) where T : Component
		{
			return this.InstantiateComponent<T>(this.CreateEmptyGameObject(gameObjectName), extraArgs);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0000D7AE File Offset: 0x0000B9AE
		public GameObject InstantiatePrefab(global::UnityEngine.Object prefab)
		{
			return this.InstantiatePrefab(prefab, GameObjectCreationParameters.Default);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0000D7BC File Offset: 0x0000B9BC
		public GameObject InstantiatePrefab(global::UnityEngine.Object prefab, Transform parentTransform)
		{
			return this.InstantiatePrefab(prefab, new GameObjectCreationParameters
			{
				ParentTransform = parentTransform
			});
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x0000D7D1 File Offset: 0x0000B9D1
		public GameObject InstantiatePrefab(global::UnityEngine.Object prefab, Vector3 position, Quaternion rotation, Transform parentTransform)
		{
			return this.InstantiatePrefab(prefab, new GameObjectCreationParameters
			{
				ParentTransform = parentTransform,
				Position = new Vector3?(position),
				Rotation = new Quaternion?(rotation)
			});
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0000D800 File Offset: 0x0000BA00
		public GameObject InstantiatePrefab(global::UnityEngine.Object prefab, GameObjectCreationParameters gameObjectBindInfo)
		{
			this.FlushBindings();
			bool flag;
			GameObject gameObject = this.CreateAndParentPrefab(prefab, gameObjectBindInfo, null, out flag);
			this.InjectGameObject(gameObject);
			if (flag)
			{
				gameObject.SetActive(true);
			}
			return gameObject;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0000D831 File Offset: 0x0000BA31
		public GameObject InstantiatePrefabResource(string resourcePath)
		{
			return this.InstantiatePrefabResource(resourcePath, GameObjectCreationParameters.Default);
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0000D83F File Offset: 0x0000BA3F
		public GameObject InstantiatePrefabResource(string resourcePath, Transform parentTransform)
		{
			return this.InstantiatePrefabResource(resourcePath, new GameObjectCreationParameters
			{
				ParentTransform = parentTransform
			});
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0000D854 File Offset: 0x0000BA54
		public GameObject InstantiatePrefabResource(string resourcePath, GameObjectCreationParameters creationInfo)
		{
			GameObject gameObject = (GameObject)Resources.Load(resourcePath);
			Assert.IsNotNull(gameObject, "Could not find prefab at resource location '{0}'".Fmt(new object[] { resourcePath }));
			return this.InstantiatePrefab(gameObject, creationInfo);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0000D88F File Offset: 0x0000BA8F
		public T InstantiatePrefabForComponent<T>(global::UnityEngine.Object prefab)
		{
			return (T)((object)this.InstantiatePrefabForComponent(typeof(T), prefab, null, new object[0]));
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0000D8AE File Offset: 0x0000BAAE
		public T InstantiatePrefabForComponent<T>(global::UnityEngine.Object prefab, IEnumerable<object> extraArgs)
		{
			return (T)((object)this.InstantiatePrefabForComponent(typeof(T), prefab, null, extraArgs));
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0000D8C8 File Offset: 0x0000BAC8
		public T InstantiatePrefabForComponent<T>(global::UnityEngine.Object prefab, Transform parentTransform)
		{
			return (T)((object)this.InstantiatePrefabForComponent(typeof(T), prefab, parentTransform, new object[0]));
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0000D8E7 File Offset: 0x0000BAE7
		public T InstantiatePrefabForComponent<T>(global::UnityEngine.Object prefab, Transform parentTransform, IEnumerable<object> extraArgs)
		{
			return (T)((object)this.InstantiatePrefabForComponent(typeof(T), prefab, parentTransform, extraArgs));
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0000D901 File Offset: 0x0000BB01
		public object InstantiatePrefabForComponent(Type concreteType, global::UnityEngine.Object prefab, Transform parentTransform, IEnumerable<object> extraArgs)
		{
			return this.InstantiatePrefabForComponent(concreteType, prefab, extraArgs, new GameObjectCreationParameters
			{
				ParentTransform = parentTransform
			});
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0000D919 File Offset: 0x0000BB19
		public object InstantiatePrefabForComponent(Type concreteType, global::UnityEngine.Object prefab, IEnumerable<object> extraArgs, GameObjectCreationParameters creationInfo)
		{
			return this.InstantiatePrefabForComponentExplicit(concreteType, prefab, InjectUtil.CreateArgList(extraArgs), creationInfo);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0000D92B File Offset: 0x0000BB2B
		public T InstantiatePrefabResourceForComponent<T>(string resourcePath)
		{
			return (T)((object)this.InstantiatePrefabResourceForComponent(typeof(T), resourcePath, null, new object[0]));
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0000D94A File Offset: 0x0000BB4A
		public T InstantiatePrefabResourceForComponent<T>(string resourcePath, IEnumerable<object> extraArgs)
		{
			return (T)((object)this.InstantiatePrefabResourceForComponent(typeof(T), resourcePath, null, extraArgs));
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0000D964 File Offset: 0x0000BB64
		public T InstantiatePrefabResourceForComponent<T>(string resourcePath, Transform parentTransform)
		{
			return (T)((object)this.InstantiatePrefabResourceForComponent(typeof(T), resourcePath, parentTransform, new object[0]));
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0000D983 File Offset: 0x0000BB83
		public T InstantiatePrefabResourceForComponent<T>(string resourcePath, Transform parentTransform, IEnumerable<object> extraArgs)
		{
			return (T)((object)this.InstantiatePrefabResourceForComponent(typeof(T), resourcePath, parentTransform, extraArgs));
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0000D99D File Offset: 0x0000BB9D
		public object InstantiatePrefabResourceForComponent(Type concreteType, string resourcePath, Transform parentTransform, IEnumerable<object> extraArgs)
		{
			Assert.That(!extraArgs.ContainsItem(null), "Null value given to factory constructor arguments when instantiating object with type '{0}'. In order to use null use InstantiatePrefabForComponentExplicit", concreteType);
			return this.InstantiatePrefabResourceForComponentExplicit(concreteType, resourcePath, InjectUtil.CreateArgList(extraArgs), new GameObjectCreationParameters
			{
				ParentTransform = parentTransform
			});
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0000D9D0 File Offset: 0x0000BBD0
		public T InstantiateScriptableObjectResource<T>(string resourcePath) where T : ScriptableObject
		{
			return this.InstantiateScriptableObjectResource<T>(resourcePath, new object[0]);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0000D9DF File Offset: 0x0000BBDF
		public T InstantiateScriptableObjectResource<T>(string resourcePath, IEnumerable<object> extraArgs) where T : ScriptableObject
		{
			return (T)((object)this.InstantiateScriptableObjectResource(typeof(T), resourcePath, extraArgs));
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0000D9F8 File Offset: 0x0000BBF8
		public object InstantiateScriptableObjectResource(Type scriptableObjectType, string resourcePath)
		{
			return this.InstantiateScriptableObjectResource(scriptableObjectType, resourcePath, new object[0]);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0000DA08 File Offset: 0x0000BC08
		public object InstantiateScriptableObjectResource(Type scriptableObjectType, string resourcePath, IEnumerable<object> extraArgs)
		{
			Assert.DerivesFromOrEqual<ScriptableObject>(scriptableObjectType);
			return this.InstantiateScriptableObjectResourceExplicit(scriptableObjectType, resourcePath, InjectUtil.CreateArgList(extraArgs));
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0000DA20 File Offset: 0x0000BC20
		public void InjectGameObject(GameObject gameObject)
		{
			this.FlushBindings();
			List<MonoBehaviour> list = new List<MonoBehaviour>();
			ZenUtilInternal.GetInjectableMonoBehaviours(gameObject, list);
			foreach (MonoBehaviour monoBehaviour in list)
			{
				this.Inject(monoBehaviour);
			}
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0000DA84 File Offset: 0x0000BC84
		public T InjectGameObjectForComponent<T>(GameObject gameObject) where T : Component
		{
			return this.InjectGameObjectForComponent<T>(gameObject, new object[0]);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0000DA93 File Offset: 0x0000BC93
		public T InjectGameObjectForComponent<T>(GameObject gameObject, IEnumerable<object> extraArgs) where T : Component
		{
			return (T)((object)this.InjectGameObjectForComponent(gameObject, typeof(T), extraArgs));
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0000DAAC File Offset: 0x0000BCAC
		public object InjectGameObjectForComponent(GameObject gameObject, Type componentType, IEnumerable<object> extraArgs)
		{
			return this.InjectGameObjectForComponentExplicit(gameObject, componentType, new InjectArgs
			{
				ExtraArgs = InjectUtil.CreateArgList(extraArgs),
				Context = new InjectContext(this, componentType, null),
				ConcreteIdentifier = null
			});
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0000DADC File Offset: 0x0000BCDC
		public Component InjectGameObjectForComponentExplicit(GameObject gameObject, Type componentType, InjectArgs args)
		{
			if (!componentType.DerivesFrom<MonoBehaviour>() && !args.ExtraArgs.IsEmpty<TypeValuePair>())
			{
				throw Assert.CreateException("Cannot inject into non-monobehaviours!  Argument list must be zero length");
			}
			List<MonoBehaviour> list = new List<MonoBehaviour>();
			ZenUtilInternal.GetInjectableMonoBehaviours(gameObject, list);
			foreach (MonoBehaviour monoBehaviour in list)
			{
				if (monoBehaviour.GetType().DerivesFromOrEqual(componentType))
				{
					this.InjectExplicit(monoBehaviour, monoBehaviour.GetType(), args);
				}
				else
				{
					this.Inject(monoBehaviour);
				}
			}
			Component[] componentsInChildren = gameObject.GetComponentsInChildren(componentType, true);
			Assert.That(!componentsInChildren.IsEmpty<Component>(), "Expected to find component with type '{0}' when injecting into game object '{1}'", componentType, gameObject.name);
			Assert.That(componentsInChildren.Length == 1, "Found multiple component with type '{0}' when injecting into game object '{1}'", componentType, gameObject.name);
			return componentsInChildren[0];
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0000DBB0 File Offset: 0x0000BDB0
		public void Inject(object injectable)
		{
			this.Inject(injectable, new object[0]);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x0000DBBF File Offset: 0x0000BDBF
		public void Inject(object injectable, IEnumerable<object> extraArgs)
		{
			this.InjectExplicit(injectable, InjectUtil.CreateArgList(extraArgs));
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0000DBCE File Offset: 0x0000BDCE
		public TContract Resolve<TContract>()
		{
			return (TContract)((object)this.Resolve(typeof(TContract)));
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0000DBE5 File Offset: 0x0000BDE5
		public object Resolve(Type contractType)
		{
			return this.ResolveId(contractType, null);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0000DBEF File Offset: 0x0000BDEF
		public TContract ResolveId<TContract>(object identifier)
		{
			return (TContract)((object)this.ResolveId(typeof(TContract), identifier));
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0000DC07 File Offset: 0x0000BE07
		public object ResolveId(Type contractType, object identifier)
		{
			return this.Resolve(new InjectContext(this, contractType, identifier));
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0000DC17 File Offset: 0x0000BE17
		public TContract TryResolve<TContract>() where TContract : class
		{
			return (TContract)((object)this.TryResolve(typeof(TContract)));
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0000DC2E File Offset: 0x0000BE2E
		public object TryResolve(Type contractType)
		{
			return this.TryResolveId(contractType, null);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0000DC38 File Offset: 0x0000BE38
		public TContract TryResolveId<TContract>(object identifier) where TContract : class
		{
			return (TContract)((object)this.TryResolveId(typeof(TContract), identifier));
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0000DC50 File Offset: 0x0000BE50
		public object TryResolveId(Type contractType, object identifier)
		{
			return this.Resolve(new InjectContext(this, contractType, identifier, true));
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x0000DC61 File Offset: 0x0000BE61
		public List<TContract> ResolveAll<TContract>()
		{
			return (List<TContract>)this.ResolveAll(typeof(TContract));
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0000DC78 File Offset: 0x0000BE78
		public IList ResolveAll(Type contractType)
		{
			return this.ResolveIdAll(contractType, null);
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0000DC82 File Offset: 0x0000BE82
		public List<TContract> ResolveIdAll<TContract>(object identifier)
		{
			return (List<TContract>)this.ResolveIdAll(typeof(TContract), identifier);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0000DC9A File Offset: 0x0000BE9A
		public IList ResolveIdAll(Type contractType, object identifier)
		{
			return this.ResolveAll(new InjectContext(this, contractType, identifier, true));
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0000DCAB File Offset: 0x0000BEAB
		public void UnbindAll()
		{
			this.FlushBindings();
			this._providers.Clear();
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0000DCBE File Offset: 0x0000BEBE
		public bool Unbind<TContract>()
		{
			return this.Unbind(typeof(TContract));
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0000DCD0 File Offset: 0x0000BED0
		public bool Unbind(Type contractType)
		{
			return this.UnbindId(contractType, null);
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x0000DCDA File Offset: 0x0000BEDA
		public bool UnbindId<TContract>(object identifier)
		{
			return this.UnbindId(typeof(TContract), identifier);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0000DCF0 File Offset: 0x0000BEF0
		public bool UnbindId(Type contractType, object identifier)
		{
			this.FlushBindings();
			BindingId bindingId = new BindingId(contractType, identifier);
			return this._providers.Remove(bindingId);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0000DD17 File Offset: 0x0000BF17
		public void UnbindInterfacesTo<TConcrete>()
		{
			this.UnbindInterfacesTo(typeof(TConcrete));
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0000DD2C File Offset: 0x0000BF2C
		public void UnbindInterfacesTo(Type concreteType)
		{
			foreach (Type type in concreteType.Interfaces())
			{
				this.Unbind(type, concreteType);
			}
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0000DD5B File Offset: 0x0000BF5B
		public bool Unbind<TContract, TConcrete>()
		{
			return this.Unbind(typeof(TContract), typeof(TConcrete));
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0000DD77 File Offset: 0x0000BF77
		public bool Unbind(Type contractType, Type concreteType)
		{
			return this.UnbindId(contractType, concreteType, null);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0000DD82 File Offset: 0x0000BF82
		public bool UnbindId<TContract, TConcrete>(object identifier)
		{
			return this.UnbindId(typeof(TContract), typeof(TConcrete), identifier);
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0000DDA0 File Offset: 0x0000BFA0
		public bool UnbindId(Type contractType, Type concreteType, object identifier)
		{
			this.FlushBindings();
			BindingId bindingId = new BindingId(contractType, identifier);
			List<DiContainer.ProviderInfo> list;
			if (!this._providers.TryGetValue(bindingId, out list))
			{
				return false;
			}
			List<DiContainer.ProviderInfo> list2 = list.Where<DiContainer.ProviderInfo>((DiContainer.ProviderInfo x) => x.Provider.GetInstanceType(new InjectContext(this, contractType, identifier)).DerivesFromOrEqual(concreteType)).ToList<DiContainer.ProviderInfo>();
			if (list2.IsEmpty<DiContainer.ProviderInfo>())
			{
				return false;
			}
			foreach (DiContainer.ProviderInfo providerInfo in list2)
			{
				Assert.That(list.Remove(providerInfo));
			}
			return true;
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0000DE68 File Offset: 0x0000C068
		public bool HasBinding(InjectContext context)
		{
			Assert.IsNotNull(context);
			this.FlushBindings();
			return this.GetProviderMatchesInternal(context).HasAtLeast<DiContainer.ProviderPair>(1);
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0000DE83 File Offset: 0x0000C083
		public bool HasBinding<TContract>()
		{
			return this.HasBinding(typeof(TContract));
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0000DE95 File Offset: 0x0000C095
		public bool HasBinding(Type contractType)
		{
			return this.HasBindingId(contractType, null);
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0000DE9F File Offset: 0x0000C09F
		public bool HasBindingId<TContract>(object identifier)
		{
			return this.HasBindingId(typeof(TContract), identifier);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0000DEB2 File Offset: 0x0000C0B2
		public bool HasBindingId(Type contractType, object identifier)
		{
			return this.HasBinding(new InjectContext(this, contractType, identifier));
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0000DEC4 File Offset: 0x0000C0C4
		public void FlushBindings()
		{
			while (!this._currentBindings.IsEmpty<IBindingFinalizer>())
			{
				IBindingFinalizer bindingFinalizer = this._currentBindings.Dequeue();
				this._isFinalizingBinding = true;
				try
				{
					bindingFinalizer.FinalizeBinding(this);
				}
				finally
				{
					this._isFinalizingBinding = false;
				}
				if (bindingFinalizer.CopyIntoAllSubContainers)
				{
					this._childBindings.Add(bindingFinalizer);
				}
			}
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0000DF28 File Offset: 0x0000C128
		public BindFinalizerWrapper StartBinding()
		{
			Assert.That(!this._isFinalizingBinding, "Attempted to start a binding during a binding finalizer.  This is not allowed, since binding finalizers should directly use AddProvider instead, to allow for bindings to be inherited properly without duplicates");
			this.FlushBindings();
			BindFinalizerWrapper bindFinalizerWrapper = new BindFinalizerWrapper();
			this._currentBindings.Enqueue(bindFinalizerWrapper);
			return bindFinalizerWrapper;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0000DF61 File Offset: 0x0000C161
		public ConcreteBinderGeneric<TContract> Rebind<TContract>()
		{
			return this.RebindId<TContract>(null);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0000DF6A File Offset: 0x0000C16A
		public ConcreteBinderGeneric<TContract> RebindId<TContract>(object identifier)
		{
			this.UnbindId<TContract>(identifier);
			return this.Bind<TContract>().WithId(identifier);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0000DF80 File Offset: 0x0000C180
		public ConcreteBinderNonGeneric Rebind(Type contractType)
		{
			return this.RebindId(contractType, null);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0000DF8A File Offset: 0x0000C18A
		public ConcreteBinderNonGeneric RebindId(Type contractType, object identifier)
		{
			this.UnbindId(contractType, identifier);
			return this.Bind(new Type[] { contractType }).WithId(identifier);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0000DFAB File Offset: 0x0000C1AB
		public ConcreteIdBinderGeneric<TContract> Bind<TContract>()
		{
			return this.Bind<TContract>(new BindInfo(typeof(TContract)));
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0000DFC4 File Offset: 0x0000C1C4
		internal ConcreteIdBinderGeneric<TContract> Bind<TContract>(BindInfo bindInfo)
		{
			Assert.That(!typeof(TContract).DerivesFrom<IPlaceholderFactory>(), "You should not use Container.Bind for factory classes.  Use Container.BindFactory instead.");
			Assert.That(bindInfo.ContractTypes.Contains(typeof(TContract)));
			return new ConcreteIdBinderGeneric<TContract>(bindInfo, this.StartBinding());
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0000E013 File Offset: 0x0000C213
		public ConcreteIdBinderNonGeneric Bind(params Type[] contractTypes)
		{
			return this.Bind(contractTypes);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0000E01C File Offset: 0x0000C21C
		public ConcreteIdBinderNonGeneric Bind(IEnumerable<Type> contractTypes)
		{
			return this.BindInternal(contractTypes, null);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0000E026 File Offset: 0x0000C226
		private ConcreteIdBinderNonGeneric BindInternal(IEnumerable<Type> contractTypes, string contextInfo)
		{
			return this.BindInternal(new BindInfo(contractTypes.ToList<Type>(), contextInfo));
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0000E03C File Offset: 0x0000C23C
		private ConcreteIdBinderNonGeneric BindInternal(BindInfo bindInfo)
		{
			Assert.That(bindInfo.ContractTypes.All<Type>((Type x) => !x.DerivesFrom<IPlaceholderFactory>()), "You should not use Container.Bind for factory classes.  Use Container.BindFactory instead.");
			return new ConcreteIdBinderNonGeneric(bindInfo, this.StartBinding());
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0000E08C File Offset: 0x0000C28C
		public ConcreteIdBinderNonGeneric Bind(Action<ConventionSelectTypesBinder> generator)
		{
			ConventionBindInfo conventionBindInfo = new ConventionBindInfo();
			generator(new ConventionSelectTypesBinder(conventionBindInfo));
			List<Type> list = conventionBindInfo.ResolveTypes();
			Assert.That(list.All<Type>((Type x) => !x.DerivesFrom<IPlaceholderFactory>()), "You should not use Container.Bind for factory classes.  Use Container.BindFactory instead.");
			return new ConcreteIdBinderNonGeneric(new BindInfo(list)
			{
				InvalidBindResponse = InvalidBindResponses.Skip
			}, this.StartBinding());
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0000E0F7 File Offset: 0x0000C2F7
		public FromBinderNonGeneric BindInterfacesTo<T>()
		{
			return this.BindInterfacesTo(typeof(T));
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0000E10C File Offset: 0x0000C30C
		public FromBinderNonGeneric BindInterfacesTo(Type type)
		{
			return this.BindInternal(new BindInfo(type.Interfaces().ToList<Type>(), "BindInterfacesTo({0})".Fmt(new object[] { type }))
			{
				RequireExplicitScope = true
			}).To(new Type[] { type });
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0000E15B File Offset: 0x0000C35B
		public FromBinderNonGeneric BindInterfacesAndSelfTo<T>()
		{
			return this.BindInterfacesAndSelfTo(typeof(T));
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0000E170 File Offset: 0x0000C370
		public FromBinderNonGeneric BindInterfacesAndSelfTo(Type type)
		{
			return this.BindInternal(new BindInfo(type.Interfaces().Concat<Type>(new Type[] { type }).ToList<Type>(), "BindInterfacesAndSelfTo({0})".Fmt(new object[] { type }))
			{
				RequireExplicitScope = true
			}).To(new Type[] { type });
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0000E1D0 File Offset: 0x0000C3D0
		public IdScopeConditionCopyNonLazyBinder BindInstance<TContract>(TContract instance)
		{
			BindInfo bindInfo = new BindInfo(typeof(TContract));
			this.StartBinding().SubFinalizer = new ScopableBindingFinalizer(bindInfo, SingletonTypes.FromInstance, instance, (DiContainer container, Type type) => new InstanceProvider(type, instance, container));
			return new IdScopeConditionCopyNonLazyBinder(bindInfo);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x0000E22C File Offset: 0x0000C42C
		public void BindInstances(params object[] instances)
		{
			foreach (object obj in instances)
			{
				Assert.That(!ZenUtilInternal.IsNull(obj), "Found null instance provided to BindInstances method");
				this.Bind(new Type[] { obj.GetType() }).FromInstance(obj);
			}
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0000E27C File Offset: 0x0000C47C
		private FactoryToChoiceIdBinder<TContract> BindFactoryInternal<TContract, TFactoryContract, TFactoryConcrete>() where TFactoryContract : IFactory where TFactoryConcrete : TFactoryContract, IFactory
		{
			BindInfo bindInfo = new BindInfo(typeof(TFactoryContract));
			FactoryBindInfo factoryBindInfo = new FactoryBindInfo(typeof(TFactoryConcrete));
			this.StartBinding().SubFinalizer = new PlaceholderFactoryBindingFinalizer<TContract>(bindInfo, factoryBindInfo);
			return new FactoryToChoiceIdBinder<TContract>(bindInfo, factoryBindInfo);
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0000E2C2 File Offset: 0x0000C4C2
		public FactoryToChoiceIdBinder<TContract> BindIFactory<TContract>()
		{
			return this.BindFactoryInternal<TContract, IFactory<TContract>, Factory<TContract>>();
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0000E2CA File Offset: 0x0000C4CA
		public FactoryToChoiceIdBinder<TContract> BindFactory<TContract, TFactory>() where TFactory : Factory<TContract>
		{
			return this.BindFactoryInternal<TContract, TFactory, TFactory>();
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0000E2D2 File Offset: 0x0000C4D2
		public FactoryToChoiceIdBinder<TContract> BindFactoryContract<TContract, TFactoryContract, TFactoryConcrete>() where TFactoryContract : IFactory where TFactoryConcrete : Factory<TContract>, TFactoryContract
		{
			return this.BindFactoryInternal<TContract, TFactoryContract, TFactoryConcrete>();
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0000E2DA File Offset: 0x0000C4DA
		public MemoryPoolInitialSizeBinder<TItemContract> BindMemoryPool<TItemContract>()
		{
			return this.BindMemoryPool<TItemContract, MemoryPool<TItemContract>>();
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0000E2E2 File Offset: 0x0000C4E2
		public MemoryPoolInitialSizeBinder<TItemContract> BindMemoryPool<TItemContract, TPool>() where TPool : IMemoryPool
		{
			return this.BindMemoryPool<TItemContract, TPool, TPool>();
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0000E2EC File Offset: 0x0000C4EC
		public MemoryPoolInitialSizeBinder<TItemContract> BindMemoryPool<TItemContract, TPoolConcrete, TPoolContract>() where TPoolConcrete : TPoolContract, IMemoryPool where TPoolContract : IMemoryPool
		{
			BindInfo bindInfo = new BindInfo(typeof(TPoolContract));
			bindInfo.ContractTypes.Add(typeof(IMemoryPool));
			FactoryBindInfo factoryBindInfo = new FactoryBindInfo(typeof(TPoolConcrete));
			MemoryPoolBindInfo memoryPoolBindInfo = new MemoryPoolBindInfo();
			this.StartBinding().SubFinalizer = new MemoryPoolBindingFinalizer<TItemContract>(bindInfo, factoryBindInfo, memoryPoolBindInfo);
			return new MemoryPoolInitialSizeBinder<TItemContract>(bindInfo, factoryBindInfo, memoryPoolBindInfo);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0000E350 File Offset: 0x0000C550
		private FactoryToChoiceIdBinder<TParam1, TContract> BindFactoryInternal<TParam1, TContract, TFactoryContract, TFactoryConcrete>() where TFactoryContract : IFactory where TFactoryConcrete : TFactoryContract, IFactory
		{
			BindInfo bindInfo = new BindInfo(typeof(TFactoryContract));
			FactoryBindInfo factoryBindInfo = new FactoryBindInfo(typeof(TFactoryConcrete));
			this.StartBinding().SubFinalizer = new PlaceholderFactoryBindingFinalizer<TContract>(bindInfo, factoryBindInfo);
			return new FactoryToChoiceIdBinder<TParam1, TContract>(bindInfo, factoryBindInfo);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0000E396 File Offset: 0x0000C596
		public FactoryToChoiceIdBinder<TParam1, TContract> BindIFactory<TParam1, TContract>()
		{
			return this.BindFactoryInternal<TParam1, TContract, IFactory<TParam1, TContract>, Factory<TParam1, TContract>>();
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0000E39E File Offset: 0x0000C59E
		public FactoryToChoiceIdBinder<TParam1, TContract> BindFactory<TParam1, TContract, TFactory>() where TFactory : Factory<TParam1, TContract>
		{
			return this.BindFactoryInternal<TParam1, TContract, TFactory, TFactory>();
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0000E3A6 File Offset: 0x0000C5A6
		public FactoryToChoiceIdBinder<TParam1, TContract> BindFactoryContract<TParam1, TContract, TFactoryContract, TFactoryConcrete>() where TFactoryContract : IFactory where TFactoryConcrete : Factory<TParam1, TContract>, TFactoryContract
		{
			return this.BindFactoryInternal<TParam1, TContract, TFactoryContract, TFactoryConcrete>();
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0000E3B0 File Offset: 0x0000C5B0
		private FactoryToChoiceIdBinder<TParam1, TParam2, TContract> BindFactoryInternal<TParam1, TParam2, TContract, TFactoryContract, TFactoryConcrete>() where TFactoryContract : IFactory where TFactoryConcrete : TFactoryContract, IFactory
		{
			BindInfo bindInfo = new BindInfo(typeof(TFactoryContract));
			FactoryBindInfo factoryBindInfo = new FactoryBindInfo(typeof(TFactoryConcrete));
			this.StartBinding().SubFinalizer = new PlaceholderFactoryBindingFinalizer<TContract>(bindInfo, factoryBindInfo);
			return new FactoryToChoiceIdBinder<TParam1, TParam2, TContract>(bindInfo, factoryBindInfo);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0000E3F6 File Offset: 0x0000C5F6
		public FactoryToChoiceIdBinder<TParam1, TParam2, TContract> BindIFactory<TParam1, TParam2, TContract>()
		{
			return this.BindFactoryInternal<TParam1, TParam2, TContract, IFactory<TParam1, TParam2, TContract>, Factory<TParam1, TParam2, TContract>>();
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0000E3FE File Offset: 0x0000C5FE
		public FactoryToChoiceIdBinder<TParam1, TParam2, TContract> BindFactory<TParam1, TParam2, TContract, TFactory>() where TFactory : Factory<TParam1, TParam2, TContract>
		{
			return this.BindFactoryInternal<TParam1, TParam2, TContract, TFactory, TFactory>();
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0000E406 File Offset: 0x0000C606
		public FactoryToChoiceIdBinder<TParam1, TParam2, TContract> BindFactoryContract<TParam1, TParam2, TContract, TFactoryContract, TFactoryConcrete>() where TFactoryContract : IFactory where TFactoryConcrete : Factory<TParam1, TParam2, TContract>, TFactoryContract
		{
			return this.BindFactoryInternal<TParam1, TParam2, TContract, TFactoryContract, TFactoryConcrete>();
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0000E410 File Offset: 0x0000C610
		private FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TContract> BindFactoryInternal<TParam1, TParam2, TParam3, TContract, TFactoryContract, TFactoryConcrete>() where TFactoryContract : IFactory where TFactoryConcrete : TFactoryContract, IFactory
		{
			BindInfo bindInfo = new BindInfo(typeof(TFactoryContract));
			FactoryBindInfo factoryBindInfo = new FactoryBindInfo(typeof(TFactoryConcrete));
			this.StartBinding().SubFinalizer = new PlaceholderFactoryBindingFinalizer<TContract>(bindInfo, factoryBindInfo);
			return new FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TContract>(bindInfo, factoryBindInfo);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0000E456 File Offset: 0x0000C656
		public FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TContract> BindIFactory<TParam1, TParam2, TParam3, TContract>()
		{
			return this.BindFactoryInternal<TParam1, TParam2, TParam3, TContract, IFactory<TParam1, TParam2, TParam3, TContract>, Factory<TParam1, TParam2, TParam3, TContract>>();
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0000E45E File Offset: 0x0000C65E
		public FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TContract> BindFactory<TParam1, TParam2, TParam3, TContract, TFactory>() where TFactory : Factory<TParam1, TParam2, TParam3, TContract>
		{
			return this.BindFactoryInternal<TParam1, TParam2, TParam3, TContract, TFactory, TFactory>();
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0000E466 File Offset: 0x0000C666
		public FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TContract> BindFactoryContract<TParam1, TParam2, TParam3, TContract, TFactoryContract, TFactoryConcrete>() where TFactoryContract : IFactory where TFactoryConcrete : Factory<TParam1, TParam2, TParam3, TContract>, TFactoryContract
		{
			return this.BindFactoryInternal<TParam1, TParam2, TParam3, TContract, TFactoryContract, TFactoryConcrete>();
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0000E470 File Offset: 0x0000C670
		private FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TParam4, TContract> BindFactoryInternal<TParam1, TParam2, TParam3, TParam4, TContract, TFactoryContract, TFactoryConcrete>() where TFactoryContract : IFactory where TFactoryConcrete : TFactoryContract, IFactory
		{
			BindInfo bindInfo = new BindInfo(typeof(TFactoryContract));
			FactoryBindInfo factoryBindInfo = new FactoryBindInfo(typeof(TFactoryConcrete));
			this.StartBinding().SubFinalizer = new PlaceholderFactoryBindingFinalizer<TContract>(bindInfo, factoryBindInfo);
			return new FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TParam4, TContract>(bindInfo, factoryBindInfo);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0000E4B6 File Offset: 0x0000C6B6
		public FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TParam4, TContract> BindIFactory<TParam1, TParam2, TParam3, TParam4, TContract>()
		{
			return this.BindFactoryInternal<TParam1, TParam2, TParam3, TParam4, TContract, IFactory<TParam1, TParam2, TParam3, TParam4, TContract>, Factory<TParam1, TParam2, TParam3, TParam4, TContract>>();
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0000E4BE File Offset: 0x0000C6BE
		public FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TParam4, TContract> BindFactory<TParam1, TParam2, TParam3, TParam4, TContract, TFactory>() where TFactory : Factory<TParam1, TParam2, TParam3, TParam4, TContract>
		{
			return this.BindFactoryInternal<TParam1, TParam2, TParam3, TParam4, TContract, TFactory, TFactory>();
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0000E4C6 File Offset: 0x0000C6C6
		public FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TParam4, TContract> BindFactoryContract<TParam1, TParam2, TParam3, TParam4, TContract, TFactoryContract, TFactoryConcrete>() where TFactoryContract : IFactory where TFactoryConcrete : Factory<TParam1, TParam2, TParam3, TParam4, TContract>, TFactoryContract
		{
			return this.BindFactoryInternal<TParam1, TParam2, TParam3, TParam4, TContract, TFactoryContract, TFactoryConcrete>();
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0000E4D0 File Offset: 0x0000C6D0
		private FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TContract> BindFactoryInternal<TParam1, TParam2, TParam3, TParam4, TParam5, TContract, TFactoryContract, TFactoryConcrete>() where TFactoryContract : IFactory where TFactoryConcrete : TFactoryContract, IFactory
		{
			BindInfo bindInfo = new BindInfo(typeof(TFactoryContract));
			FactoryBindInfo factoryBindInfo = new FactoryBindInfo(typeof(TFactoryConcrete));
			this.StartBinding().SubFinalizer = new PlaceholderFactoryBindingFinalizer<TContract>(bindInfo, factoryBindInfo);
			return new FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TContract>(bindInfo, factoryBindInfo);
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0000E516 File Offset: 0x0000C716
		public FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TContract> BindIFactory<TParam1, TParam2, TParam3, TParam4, TParam5, TContract>()
		{
			return this.BindFactoryInternal<TParam1, TParam2, TParam3, TParam4, TParam5, TContract, IFactory<TParam1, TParam2, TParam3, TParam4, TParam5, TContract>, Factory<TParam1, TParam2, TParam3, TParam4, TParam5, TContract>>();
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0000E51E File Offset: 0x0000C71E
		public FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TContract> BindFactory<TParam1, TParam2, TParam3, TParam4, TParam5, TContract, TFactory>() where TFactory : Factory<TParam1, TParam2, TParam3, TParam4, TParam5, TContract>
		{
			return this.BindFactoryInternal<TParam1, TParam2, TParam3, TParam4, TParam5, TContract, TFactory, TFactory>();
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0000E526 File Offset: 0x0000C726
		public FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TContract> BindFactoryContract<TParam1, TParam2, TParam3, TParam4, TParam5, TContract, TFactoryContract, TFactoryConcrete>() where TFactoryContract : IFactory where TFactoryConcrete : Factory<TParam1, TParam2, TParam3, TParam4, TParam5, TContract>, TFactoryContract
		{
			return this.BindFactoryInternal<TParam1, TParam2, TParam3, TParam4, TParam5, TContract, TFactoryContract, TFactoryConcrete>();
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0000E52E File Offset: 0x0000C72E
		public T InstantiateExplicit<T>(List<TypeValuePair> extraArgs)
		{
			return (T)((object)this.InstantiateExplicit(typeof(T), extraArgs));
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0000E548 File Offset: 0x0000C748
		public object InstantiateExplicit(Type concreteType, List<TypeValuePair> extraArgs)
		{
			bool flag = true;
			return this.InstantiateExplicit(concreteType, flag, new InjectArgs
			{
				ExtraArgs = extraArgs,
				Context = new InjectContext(this, concreteType, null),
				ConcreteIdentifier = null
			});
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0000E580 File Offset: 0x0000C780
		public object InstantiateExplicit(Type concreteType, bool autoInject, InjectArgs args)
		{
			if (this.IsValidating)
			{
				try
				{
					return this.InstantiateInternal(concreteType, autoInject, args);
				}
				catch (Exception ex)
				{
					Log.ErrorException(ex);
					return new ValidationMarker(concreteType, true);
				}
			}
			return this.InstantiateInternal(concreteType, autoInject, args);
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0000E5CC File Offset: 0x0000C7CC
		public Component InstantiateComponentExplicit(Type componentType, GameObject gameObject, List<TypeValuePair> extraArgs)
		{
			Assert.That(componentType.DerivesFrom<Component>());
			this.FlushBindings();
			Component component = gameObject.AddComponent(componentType);
			this.InjectExplicit(component, extraArgs);
			return component;
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0000E5FC File Offset: 0x0000C7FC
		public object InstantiateScriptableObjectResourceExplicit(Type scriptableObjectType, string resourcePath, List<TypeValuePair> extraArgs)
		{
			global::UnityEngine.Object[] array = Resources.LoadAll(resourcePath, scriptableObjectType);
			Assert.That(!array.IsEmpty<global::UnityEngine.Object>(), "Could not find resource at path '{0}' with type '{1}'", resourcePath, scriptableObjectType);
			Assert.That(array.Length == 1, "Found multiple scriptable objects at path '{0}' when only 1 was expected with type '{1}'", resourcePath, scriptableObjectType);
			global::UnityEngine.Object @object = global::UnityEngine.Object.Instantiate(array.Single<global::UnityEngine.Object>());
			this.InjectExplicit(@object, extraArgs);
			return @object;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0000E64B File Offset: 0x0000C84B
		public object InstantiatePrefabResourceForComponentExplicit(Type componentType, string resourcePath, List<TypeValuePair> extraArgs, GameObjectCreationParameters creationInfo)
		{
			return this.InstantiatePrefabResourceForComponentExplicit(componentType, resourcePath, new InjectArgs
			{
				ExtraArgs = extraArgs,
				Context = new InjectContext(this, componentType, null)
			}, creationInfo);
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0000E674 File Offset: 0x0000C874
		public object InstantiatePrefabResourceForComponentExplicit(Type componentType, string resourcePath, InjectArgs args, GameObjectCreationParameters creationInfo)
		{
			GameObject gameObject = (GameObject)Resources.Load(resourcePath);
			Assert.IsNotNull(gameObject, "Could not find prefab at resource location '{0}'".Fmt(new object[] { resourcePath }));
			return this.InstantiatePrefabForComponentExplicit(componentType, gameObject, args, creationInfo);
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0000E6B2 File Offset: 0x0000C8B2
		public object InstantiatePrefabForComponentExplicit(Type componentType, global::UnityEngine.Object prefab, List<TypeValuePair> extraArgs)
		{
			return this.InstantiatePrefabForComponentExplicit(componentType, prefab, extraArgs, GameObjectCreationParameters.Default);
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0000E6C2 File Offset: 0x0000C8C2
		public object InstantiatePrefabForComponentExplicit(Type componentType, global::UnityEngine.Object prefab, List<TypeValuePair> extraArgs, GameObjectCreationParameters gameObjectBindInfo)
		{
			return this.InstantiatePrefabForComponentExplicit(componentType, prefab, new InjectArgs
			{
				ExtraArgs = extraArgs,
				Context = new InjectContext(this, componentType, null)
			}, gameObjectBindInfo);
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0000E6E8 File Offset: 0x0000C8E8
		public object InstantiatePrefabForComponentExplicit(Type componentType, global::UnityEngine.Object prefab, InjectArgs args, GameObjectCreationParameters gameObjectBindInfo)
		{
			Assert.That(!this.AssertOnNewGameObjects, "Given DiContainer does not support creating new game objects");
			this.FlushBindings();
			Assert.That(componentType.IsInterface() || componentType.DerivesFrom<Component>(), "Expected type '{0}' to derive from UnityEngine.Component", componentType);
			bool flag;
			GameObject gameObject = this.CreateAndParentPrefab(prefab, gameObjectBindInfo, args.Context, out flag);
			object obj = this.InjectGameObjectForComponentExplicit(gameObject, componentType, args);
			if (flag)
			{
				gameObject.SetActive(true);
			}
			return obj;
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0000E74F File Offset: 0x0000C94F
		public void BindExecutionOrder<T>(int order)
		{
			this.BindExecutionOrder(typeof(T), order);
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0000E764 File Offset: 0x0000C964
		public void BindExecutionOrder(Type type, int order)
		{
			Assert.That(type.DerivesFrom<ITickable>() || type.DerivesFrom<IInitializable>() || type.DerivesFrom<IDisposable>() || type.DerivesFrom<ILateDisposable>() || type.DerivesFrom<IFixedTickable>() || type.DerivesFrom<ILateTickable>(), "Expected type '{0}' to derive from one or more of the following interfaces: ITickable, IInitializable, ILateTickable, IFixedTickable, IDisposable, ILateDisposable", type);
			if (type.DerivesFrom<ITickable>())
			{
				this.BindTickableExecutionOrder(type, order);
			}
			if (type.DerivesFrom<IInitializable>())
			{
				this.BindInitializableExecutionOrder(type, order);
			}
			if (type.DerivesFrom<IDisposable>())
			{
				this.BindDisposableExecutionOrder(type, order);
			}
			if (type.DerivesFrom<ILateDisposable>())
			{
				this.BindLateDisposableExecutionOrder(type, order);
			}
			if (type.DerivesFrom<IFixedTickable>())
			{
				this.BindFixedTickableExecutionOrder(type, order);
			}
			if (type.DerivesFrom<ILateTickable>())
			{
				this.BindLateTickableExecutionOrder(type, order);
			}
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0000E80D File Offset: 0x0000CA0D
		public void BindTickableExecutionOrder<T>(int order) where T : ITickable
		{
			this.BindTickableExecutionOrder(typeof(T), order);
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0000E820 File Offset: 0x0000CA20
		public void BindTickableExecutionOrder(Type type, int order)
		{
			Assert.That(type.DerivesFrom<ITickable>(), "Expected type '{0}' to derive from ITickable", type);
			this.BindInstance<ValuePair<Type, int>>(ValuePair.New<Type, int>(type, order)).WhenInjectedInto<TickableManager>();
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0000E846 File Offset: 0x0000CA46
		public void BindInitializableExecutionOrder<T>(int order) where T : IInitializable
		{
			this.BindInitializableExecutionOrder(typeof(T), order);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0000E859 File Offset: 0x0000CA59
		public void BindInitializableExecutionOrder(Type type, int order)
		{
			Assert.That(type.DerivesFrom<IInitializable>(), "Expected type '{0}' to derive from IInitializable", type);
			this.BindInstance<ValuePair<Type, int>>(ValuePair.New<Type, int>(type, order)).WhenInjectedInto<InitializableManager>();
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0000E87F File Offset: 0x0000CA7F
		public void BindDisposableExecutionOrder<T>(int order) where T : IDisposable
		{
			this.BindDisposableExecutionOrder(typeof(T), order);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0000E892 File Offset: 0x0000CA92
		public void BindLateDisposableExecutionOrder<T>(int order) where T : ILateDisposable
		{
			this.BindLateDisposableExecutionOrder(typeof(T), order);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0000E8A5 File Offset: 0x0000CAA5
		public void BindDisposableExecutionOrder(Type type, int order)
		{
			Assert.That(type.DerivesFrom<IDisposable>(), "Expected type '{0}' to derive from IDisposable", type);
			this.BindInstance<ValuePair<Type, int>>(ValuePair.New<Type, int>(type, order)).WhenInjectedInto<DisposableManager>();
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0000E8CB File Offset: 0x0000CACB
		public void BindLateDisposableExecutionOrder(Type type, int order)
		{
			Assert.That(type.DerivesFrom<ILateDisposable>(), "Expected type '{0}' to derive from ILateDisposable", type);
			this.BindInstance<ValuePair<Type, int>>(ValuePair.New<Type, int>(type, order)).WithId("Late").WhenInjectedInto<DisposableManager>();
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0000E8FB File Offset: 0x0000CAFB
		public void BindFixedTickableExecutionOrder<T>(int order) where T : IFixedTickable
		{
			this.BindFixedTickableExecutionOrder(typeof(T), order);
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0000E90E File Offset: 0x0000CB0E
		public void BindFixedTickableExecutionOrder(Type type, int order)
		{
			Assert.That(type.DerivesFrom<IFixedTickable>(), "Expected type '{0}' to derive from IFixedTickable", type);
			this.Bind<ValuePair<Type, int>>().WithId("Fixed").FromInstance(ValuePair.New<Type, int>(type, order))
				.WhenInjectedInto<TickableManager>();
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0000E943 File Offset: 0x0000CB43
		public void BindLateTickableExecutionOrder<T>(int order) where T : ILateTickable
		{
			this.BindLateTickableExecutionOrder(typeof(T), order);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0000E956 File Offset: 0x0000CB56
		public void BindLateTickableExecutionOrder(Type type, int order)
		{
			Assert.That(type.DerivesFrom<ILateTickable>(), "Expected type '{0}' to derive from ILateTickable", type);
			this.Bind<ValuePair<Type, int>>().WithId("Late").FromInstance(ValuePair.New<Type, int>(type, order))
				.WhenInjectedInto<TickableManager>();
		}

		// Token: 0x040000BF RID: 191
		private readonly Dictionary<BindingId, List<DiContainer.ProviderInfo>> _providers = new Dictionary<BindingId, List<DiContainer.ProviderInfo>>();

		// Token: 0x040000C0 RID: 192
		private readonly List<DiContainer> _parentContainers = new List<DiContainer>();

		// Token: 0x040000C1 RID: 193
		private readonly List<DiContainer> _ancestorContainers = new List<DiContainer>();

		// Token: 0x040000C2 RID: 194
		private readonly Stack<DiContainer.LookupId> _resolvesInProgress = new Stack<DiContainer.LookupId>();

		// Token: 0x040000C3 RID: 195
		private readonly SingletonProviderCreator _singletonProviderCreator;

		// Token: 0x040000C4 RID: 196
		private readonly SingletonMarkRegistry _singletonMarkRegistry;

		// Token: 0x040000C5 RID: 197
		private readonly LazyInstanceInjector _lazyInjector;

		// Token: 0x040000C6 RID: 198
		private readonly Queue<IBindingFinalizer> _currentBindings = new Queue<IBindingFinalizer>();

		// Token: 0x040000C7 RID: 199
		private readonly List<IBindingFinalizer> _childBindings = new List<IBindingFinalizer>();

		// Token: 0x040000C8 RID: 200
		private readonly List<ILazy> _lateBindingsToValidate = new List<ILazy>();

		// Token: 0x040000C9 RID: 201
		private Context _context;

		// Token: 0x040000CA RID: 202
		private bool _isFinalizingBinding;

		// Token: 0x040000CB RID: 203
		private bool _isValidating;

		// Token: 0x040000CC RID: 204
		private bool _isInstalling;

		// Token: 0x040000CD RID: 205
		private bool _hasDisplayedInstallWarning;

		// Token: 0x0200022C RID: 556
		private class ProviderPair
		{
			// Token: 0x06000A1D RID: 2589 RVA: 0x0001969E File Offset: 0x0001789E
			public ProviderPair(DiContainer.ProviderInfo providerInfo, DiContainer container)
			{
				this.ProviderInfo = providerInfo;
				this.Container = container;
			}

			// Token: 0x17000111 RID: 273
			// (get) Token: 0x06000A1E RID: 2590 RVA: 0x000196B4 File Offset: 0x000178B4
			// (set) Token: 0x06000A1F RID: 2591 RVA: 0x000196BC File Offset: 0x000178BC
			public DiContainer.ProviderInfo ProviderInfo { get; private set; }

			// Token: 0x17000112 RID: 274
			// (get) Token: 0x06000A20 RID: 2592 RVA: 0x000196C5 File Offset: 0x000178C5
			// (set) Token: 0x06000A21 RID: 2593 RVA: 0x000196CD File Offset: 0x000178CD
			public DiContainer Container { get; private set; }
		}

		// Token: 0x0200022D RID: 557
		public enum ProviderLookupResult
		{
			// Token: 0x040003E3 RID: 995
			Success,
			// Token: 0x040003E4 RID: 996
			Multiple,
			// Token: 0x040003E5 RID: 997
			None
		}

		// Token: 0x0200022E RID: 558
		private struct LookupId
		{
			// Token: 0x06000A22 RID: 2594 RVA: 0x000196D6 File Offset: 0x000178D6
			public LookupId(IProvider provider, BindingId bindingId)
			{
				this.Provider = provider;
				this.BindingId = bindingId;
			}

			// Token: 0x040003E6 RID: 998
			public readonly IProvider Provider;

			// Token: 0x040003E7 RID: 999
			public readonly BindingId BindingId;
		}

		// Token: 0x0200022F RID: 559
		public class ProviderInfo
		{
			// Token: 0x06000A23 RID: 2595 RVA: 0x000196E6 File Offset: 0x000178E6
			public ProviderInfo(IProvider provider, BindingCondition condition, bool nonLazy)
			{
				this.Provider = provider;
				this.Condition = condition;
				this.NonLazy = nonLazy;
			}

			// Token: 0x17000113 RID: 275
			// (get) Token: 0x06000A24 RID: 2596 RVA: 0x00019703 File Offset: 0x00017903
			// (set) Token: 0x06000A25 RID: 2597 RVA: 0x0001970B File Offset: 0x0001790B
			public bool NonLazy { get; private set; }

			// Token: 0x17000114 RID: 276
			// (get) Token: 0x06000A26 RID: 2598 RVA: 0x00019714 File Offset: 0x00017914
			// (set) Token: 0x06000A27 RID: 2599 RVA: 0x0001971C File Offset: 0x0001791C
			public IProvider Provider { get; private set; }

			// Token: 0x17000115 RID: 277
			// (get) Token: 0x06000A28 RID: 2600 RVA: 0x00019725 File Offset: 0x00017925
			// (set) Token: 0x06000A29 RID: 2601 RVA: 0x0001972D File Offset: 0x0001792D
			public BindingCondition Condition { get; private set; }
		}
	}
}
