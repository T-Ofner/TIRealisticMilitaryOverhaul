using System;
using System.Collections.Generic;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000FC RID: 252
	public class PrefabResourceSingletonProviderCreator
	{
		// Token: 0x060005EF RID: 1519 RVA: 0x0000F64A File Offset: 0x0000D84A
		public PrefabResourceSingletonProviderCreator(DiContainer container, SingletonMarkRegistry markRegistry)
		{
			this._markRegistry = markRegistry;
			this._container = container;
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0000F66C File Offset: 0x0000D86C
		public IProvider CreateProvider(string resourcePath, Type resultType, GameObjectCreationParameters gameObjectBindInfo, List<TypeValuePair> extraArguments, object concreteIdentifier, Func<Type, IPrefabInstantiator, IProvider> providerFactory)
		{
			this._markRegistry.MarkSingleton(resultType, concreteIdentifier, SingletonTypes.FromPrefabResource);
			PrefabResourceSingletonProviderCreator.PrefabId prefabId = new PrefabResourceSingletonProviderCreator.PrefabId(concreteIdentifier, resourcePath);
			IPrefabInstantiator prefabInstantiator;
			if (this._prefabCreators.TryGetValue(prefabId, out prefabInstantiator))
			{
				Assert.That(prefabInstantiator.ExtraArguments.IsEmpty<TypeValuePair>() && extraArguments.IsEmpty<TypeValuePair>(), "Ambiguous creation parameters (arguments) when using ToPrefabResource with AsSingle");
				Assert.IsEqual(prefabInstantiator.GameObjectCreationParameters, gameObjectBindInfo, "Ambiguous creation parameters (gameObject name/parent info) when using ToPrefabResource with AsSingle");
			}
			else
			{
				prefabInstantiator = new PrefabInstantiatorCached(new PrefabInstantiator(this._container, gameObjectBindInfo, resultType, extraArguments, new PrefabProviderResource(resourcePath)));
				this._prefabCreators.Add(prefabId, prefabInstantiator);
			}
			if (resultType == typeof(GameObject))
			{
				return new PrefabGameObjectProvider(prefabInstantiator);
			}
			return providerFactory(resultType, prefabInstantiator);
		}

		// Token: 0x04000120 RID: 288
		private readonly SingletonMarkRegistry _markRegistry;

		// Token: 0x04000121 RID: 289
		private readonly DiContainer _container;

		// Token: 0x04000122 RID: 290
		private readonly Dictionary<PrefabResourceSingletonProviderCreator.PrefabId, IPrefabInstantiator> _prefabCreators = new Dictionary<PrefabResourceSingletonProviderCreator.PrefabId, IPrefabInstantiator>();

		// Token: 0x02000261 RID: 609
		private class PrefabId : IEquatable<PrefabResourceSingletonProviderCreator.PrefabId>
		{
			// Token: 0x06000B38 RID: 2872 RVA: 0x0001D0C3 File Offset: 0x0001B2C3
			public PrefabId(object concreteIdentifier, string resourcePath)
			{
				Assert.IsNotNull(resourcePath);
				this.ConcreteIdentifier = concreteIdentifier;
				this.ResourcePath = resourcePath;
			}

			// Token: 0x06000B39 RID: 2873 RVA: 0x0001D0DF File Offset: 0x0001B2DF
			public override int GetHashCode()
			{
				return (17 * 29 + ((this.ConcreteIdentifier == null) ? 0 : this.ConcreteIdentifier.GetHashCode())) * 29 + this.ResourcePath.GetHashCode();
			}

			// Token: 0x06000B3A RID: 2874 RVA: 0x0001D10C File Offset: 0x0001B30C
			public override bool Equals(object other)
			{
				return other is PrefabResourceSingletonProviderCreator.PrefabId && (PrefabResourceSingletonProviderCreator.PrefabId)other == this;
			}

			// Token: 0x06000B3B RID: 2875 RVA: 0x0001D124 File Offset: 0x0001B324
			public bool Equals(PrefabResourceSingletonProviderCreator.PrefabId that)
			{
				return this == that;
			}

			// Token: 0x06000B3C RID: 2876 RVA: 0x0001D12D File Offset: 0x0001B32D
			public static bool operator ==(PrefabResourceSingletonProviderCreator.PrefabId left, PrefabResourceSingletonProviderCreator.PrefabId right)
			{
				return object.Equals(left.ResourcePath, right.ResourcePath) && object.Equals(left.ConcreteIdentifier, right.ConcreteIdentifier);
			}

			// Token: 0x06000B3D RID: 2877 RVA: 0x0001D155 File Offset: 0x0001B355
			public static bool operator !=(PrefabResourceSingletonProviderCreator.PrefabId left, PrefabResourceSingletonProviderCreator.PrefabId right)
			{
				return !left.Equals(right);
			}

			// Token: 0x040004D6 RID: 1238
			public readonly object ConcreteIdentifier;

			// Token: 0x040004D7 RID: 1239
			public readonly string ResourcePath;
		}
	}
}
