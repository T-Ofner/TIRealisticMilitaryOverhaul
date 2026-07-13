using System;
using System.Collections.Generic;
using ModestTree;
using UnityEngine;
using Zenject.Internal;

namespace Zenject
{
	// Token: 0x02000107 RID: 263
	public class SubContainerSingletonProviderCreatorByNewPrefab
	{
		// Token: 0x06000618 RID: 1560 RVA: 0x0000FDE4 File Offset: 0x0000DFE4
		public SubContainerSingletonProviderCreatorByNewPrefab(DiContainer container, SingletonMarkRegistry markRegistry)
		{
			this._markRegistry = markRegistry;
			this._container = container;
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0000FE08 File Offset: 0x0000E008
		public IProvider CreateProvider(Type resultType, object concreteIdentifier, global::UnityEngine.Object prefab, object identifier, GameObjectCreationParameters gameObjectBindInfo)
		{
			this._markRegistry.MarkSingleton(resultType, concreteIdentifier, SingletonTypes.FromSubContainerPrefab);
			SubContainerSingletonProviderCreatorByNewPrefab.CustomSingletonId customSingletonId = new SubContainerSingletonProviderCreatorByNewPrefab.CustomSingletonId(concreteIdentifier, prefab);
			SubContainerSingletonProviderCreatorByNewPrefab.CreatorInfo creatorInfo;
			if (this._subContainerCreators.TryGetValue(customSingletonId, out creatorInfo))
			{
				Assert.IsEqual(creatorInfo.GameObjectCreationParameters, gameObjectBindInfo, "Ambiguous creation parameters (game object name/parent info) when using ToSubContainerPrefab with AsSingle");
			}
			else
			{
				SubContainerCreatorCached subContainerCreatorCached = new SubContainerCreatorCached(new SubContainerCreatorByNewPrefab(this._container, new PrefabProvider(prefab), gameObjectBindInfo));
				creatorInfo = new SubContainerSingletonProviderCreatorByNewPrefab.CreatorInfo(gameObjectBindInfo, subContainerCreatorCached);
				this._subContainerCreators.Add(customSingletonId, creatorInfo);
			}
			return new SubContainerDependencyProvider(resultType, identifier, creatorInfo.Creator);
		}

		// Token: 0x04000150 RID: 336
		private readonly SingletonMarkRegistry _markRegistry;

		// Token: 0x04000151 RID: 337
		private readonly DiContainer _container;

		// Token: 0x04000152 RID: 338
		private readonly Dictionary<SubContainerSingletonProviderCreatorByNewPrefab.CustomSingletonId, SubContainerSingletonProviderCreatorByNewPrefab.CreatorInfo> _subContainerCreators = new Dictionary<SubContainerSingletonProviderCreatorByNewPrefab.CustomSingletonId, SubContainerSingletonProviderCreatorByNewPrefab.CreatorInfo>();

		// Token: 0x02000268 RID: 616
		private class CustomSingletonId : IEquatable<SubContainerSingletonProviderCreatorByNewPrefab.CustomSingletonId>
		{
			// Token: 0x06000B5F RID: 2911 RVA: 0x0001D522 File Offset: 0x0001B722
			public CustomSingletonId(object concreteIdentifier, global::UnityEngine.Object prefab)
			{
				this.ConcreteIdentifier = concreteIdentifier;
				this.Prefab = prefab;
			}

			// Token: 0x06000B60 RID: 2912 RVA: 0x0001D538 File Offset: 0x0001B738
			public override int GetHashCode()
			{
				return (17 * 29 + ((this.ConcreteIdentifier == null) ? 0 : this.ConcreteIdentifier.GetHashCode())) * 29 + (ZenUtilInternal.IsNull(this.Prefab) ? 0 : this.Prefab.GetHashCode());
			}

			// Token: 0x06000B61 RID: 2913 RVA: 0x0001D575 File Offset: 0x0001B775
			public override bool Equals(object other)
			{
				return other is SubContainerSingletonProviderCreatorByNewPrefab.CustomSingletonId && (SubContainerSingletonProviderCreatorByNewPrefab.CustomSingletonId)other == this;
			}

			// Token: 0x06000B62 RID: 2914 RVA: 0x0001D58D File Offset: 0x0001B78D
			public bool Equals(SubContainerSingletonProviderCreatorByNewPrefab.CustomSingletonId that)
			{
				return this == that;
			}

			// Token: 0x06000B63 RID: 2915 RVA: 0x0001D596 File Offset: 0x0001B796
			public static bool operator ==(SubContainerSingletonProviderCreatorByNewPrefab.CustomSingletonId left, SubContainerSingletonProviderCreatorByNewPrefab.CustomSingletonId right)
			{
				return object.Equals(left.Prefab, right.Prefab) && object.Equals(left.ConcreteIdentifier, right.ConcreteIdentifier);
			}

			// Token: 0x06000B64 RID: 2916 RVA: 0x0001D5BE File Offset: 0x0001B7BE
			public static bool operator !=(SubContainerSingletonProviderCreatorByNewPrefab.CustomSingletonId left, SubContainerSingletonProviderCreatorByNewPrefab.CustomSingletonId right)
			{
				return !left.Equals(right);
			}

			// Token: 0x040004E5 RID: 1253
			public readonly object ConcreteIdentifier;

			// Token: 0x040004E6 RID: 1254
			public readonly global::UnityEngine.Object Prefab;
		}

		// Token: 0x02000269 RID: 617
		private class CreatorInfo
		{
			// Token: 0x06000B65 RID: 2917 RVA: 0x0001D5CA File Offset: 0x0001B7CA
			public CreatorInfo(GameObjectCreationParameters gameObjectBindInfo, ISubContainerCreator creator)
			{
				this.GameObjectCreationParameters = gameObjectBindInfo;
				this.Creator = creator;
			}

			// Token: 0x17000166 RID: 358
			// (get) Token: 0x06000B66 RID: 2918 RVA: 0x0001D5E0 File Offset: 0x0001B7E0
			// (set) Token: 0x06000B67 RID: 2919 RVA: 0x0001D5E8 File Offset: 0x0001B7E8
			public GameObjectCreationParameters GameObjectCreationParameters { get; private set; }

			// Token: 0x17000167 RID: 359
			// (get) Token: 0x06000B68 RID: 2920 RVA: 0x0001D5F1 File Offset: 0x0001B7F1
			// (set) Token: 0x06000B69 RID: 2921 RVA: 0x0001D5F9 File Offset: 0x0001B7F9
			public ISubContainerCreator Creator { get; private set; }
		}
	}
}
