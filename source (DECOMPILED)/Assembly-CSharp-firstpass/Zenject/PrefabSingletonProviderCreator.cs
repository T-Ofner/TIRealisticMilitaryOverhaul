using System;
using System.Collections.Generic;
using ModestTree;
using UnityEngine;
using Zenject.Internal;

namespace Zenject
{
	// Token: 0x020000FD RID: 253
	public class PrefabSingletonProviderCreator
	{
		// Token: 0x060005F1 RID: 1521 RVA: 0x0000F71F File Offset: 0x0000D91F
		public PrefabSingletonProviderCreator(DiContainer container, SingletonMarkRegistry markRegistry)
		{
			this._markRegistry = markRegistry;
			this._container = container;
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0000F740 File Offset: 0x0000D940
		public IProvider CreateProvider(global::UnityEngine.Object prefab, Type resultType, GameObjectCreationParameters gameObjectBindInfo, List<TypeValuePair> extraArguments, object concreteIdentifier, Func<Type, IPrefabInstantiator, IProvider> providerFactory)
		{
			PrefabSingletonProviderCreator.PrefabId prefabId = new PrefabSingletonProviderCreator.PrefabId(concreteIdentifier, prefab);
			this._markRegistry.MarkSingleton(resultType, concreteIdentifier, SingletonTypes.FromPrefab);
			IPrefabInstantiator prefabInstantiator;
			if (this._prefabCreators.TryGetValue(prefabId, out prefabInstantiator))
			{
				Assert.That(prefabInstantiator.ExtraArguments.IsEmpty<TypeValuePair>() && extraArguments.IsEmpty<TypeValuePair>(), "Ambiguous creation parameters (arguments) when using ToPrefab with AsSingle");
				Assert.IsEqual(prefabInstantiator.GameObjectCreationParameters, gameObjectBindInfo, "Ambiguous creation parameters (game object naming/parent info) when using ToPrefab with AsSingle");
			}
			else
			{
				prefabInstantiator = new PrefabInstantiatorCached(new PrefabInstantiator(this._container, gameObjectBindInfo, resultType, extraArguments, new PrefabProvider(prefab)));
				this._prefabCreators.Add(prefabId, prefabInstantiator);
			}
			if (resultType == typeof(GameObject))
			{
				return new PrefabGameObjectProvider(prefabInstantiator);
			}
			return providerFactory(resultType, prefabInstantiator);
		}

		// Token: 0x04000123 RID: 291
		private readonly SingletonMarkRegistry _markRegistry;

		// Token: 0x04000124 RID: 292
		private readonly DiContainer _container;

		// Token: 0x04000125 RID: 293
		private readonly Dictionary<PrefabSingletonProviderCreator.PrefabId, IPrefabInstantiator> _prefabCreators = new Dictionary<PrefabSingletonProviderCreator.PrefabId, IPrefabInstantiator>();

		// Token: 0x02000262 RID: 610
		private class PrefabId : IEquatable<PrefabSingletonProviderCreator.PrefabId>
		{
			// Token: 0x06000B3E RID: 2878 RVA: 0x0001D161 File Offset: 0x0001B361
			public PrefabId(object concreteIdentifier, global::UnityEngine.Object prefab)
			{
				Assert.IsNotNull(prefab);
				this.ConcreteIdentifier = concreteIdentifier;
				this.Prefab = prefab;
			}

			// Token: 0x06000B3F RID: 2879 RVA: 0x0001D17D File Offset: 0x0001B37D
			public override int GetHashCode()
			{
				return (17 * 29 + ((this.ConcreteIdentifier == null) ? 0 : this.ConcreteIdentifier.GetHashCode())) * 29 + (ZenUtilInternal.IsNull(this.Prefab) ? 0 : this.Prefab.GetHashCode());
			}

			// Token: 0x06000B40 RID: 2880 RVA: 0x0001D1BA File Offset: 0x0001B3BA
			public override bool Equals(object other)
			{
				return other is PrefabSingletonProviderCreator.PrefabId && (PrefabSingletonProviderCreator.PrefabId)other == this;
			}

			// Token: 0x06000B41 RID: 2881 RVA: 0x0001D1D2 File Offset: 0x0001B3D2
			public bool Equals(PrefabSingletonProviderCreator.PrefabId that)
			{
				return this == that;
			}

			// Token: 0x06000B42 RID: 2882 RVA: 0x0001D1DB File Offset: 0x0001B3DB
			public static bool operator ==(PrefabSingletonProviderCreator.PrefabId left, PrefabSingletonProviderCreator.PrefabId right)
			{
				return object.Equals(left.Prefab, right.Prefab) && object.Equals(left.ConcreteIdentifier, right.ConcreteIdentifier);
			}

			// Token: 0x06000B43 RID: 2883 RVA: 0x0001D203 File Offset: 0x0001B403
			public static bool operator !=(PrefabSingletonProviderCreator.PrefabId left, PrefabSingletonProviderCreator.PrefabId right)
			{
				return !left.Equals(right);
			}

			// Token: 0x040004D8 RID: 1240
			public readonly object ConcreteIdentifier;

			// Token: 0x040004D9 RID: 1241
			public readonly global::UnityEngine.Object Prefab;
		}
	}
}
