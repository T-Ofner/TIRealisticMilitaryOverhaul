using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000108 RID: 264
	public class SubContainerSingletonProviderCreatorByNewPrefabResource
	{
		// Token: 0x0600061A RID: 1562 RVA: 0x0000FE8D File Offset: 0x0000E08D
		public SubContainerSingletonProviderCreatorByNewPrefabResource(DiContainer container, SingletonMarkRegistry markRegistry)
		{
			this._markRegistry = markRegistry;
			this._container = container;
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0000FEB0 File Offset: 0x0000E0B0
		public IProvider CreateProvider(Type resultType, object concreteIdentifier, string resourcePath, object identifier, GameObjectCreationParameters gameObjectBindInfo)
		{
			this._markRegistry.MarkSingleton(resultType, concreteIdentifier, SingletonTypes.FromSubContainerPrefabResource);
			SubContainerSingletonProviderCreatorByNewPrefabResource.CustomSingletonId customSingletonId = new SubContainerSingletonProviderCreatorByNewPrefabResource.CustomSingletonId(concreteIdentifier, resourcePath);
			SubContainerSingletonProviderCreatorByNewPrefabResource.CreatorInfo creatorInfo;
			if (this._subContainerCreators.TryGetValue(customSingletonId, out creatorInfo))
			{
				Assert.IsEqual(creatorInfo.GameObjectCreationParameters, gameObjectBindInfo, "Ambiguous creation parameters (game object name / parent info) when using ToSubContainerPrefab with AsSingle");
			}
			else
			{
				SubContainerCreatorCached subContainerCreatorCached = new SubContainerCreatorCached(new SubContainerCreatorByNewPrefab(this._container, new PrefabProviderResource(resourcePath), gameObjectBindInfo));
				creatorInfo = new SubContainerSingletonProviderCreatorByNewPrefabResource.CreatorInfo(gameObjectBindInfo, subContainerCreatorCached);
				this._subContainerCreators.Add(customSingletonId, creatorInfo);
			}
			return new SubContainerDependencyProvider(resultType, identifier, creatorInfo.Creator);
		}

		// Token: 0x04000153 RID: 339
		private readonly SingletonMarkRegistry _markRegistry;

		// Token: 0x04000154 RID: 340
		private readonly DiContainer _container;

		// Token: 0x04000155 RID: 341
		private readonly Dictionary<SubContainerSingletonProviderCreatorByNewPrefabResource.CustomSingletonId, SubContainerSingletonProviderCreatorByNewPrefabResource.CreatorInfo> _subContainerCreators = new Dictionary<SubContainerSingletonProviderCreatorByNewPrefabResource.CustomSingletonId, SubContainerSingletonProviderCreatorByNewPrefabResource.CreatorInfo>();

		// Token: 0x0200026A RID: 618
		private class CustomSingletonId : IEquatable<SubContainerSingletonProviderCreatorByNewPrefabResource.CustomSingletonId>
		{
			// Token: 0x06000B6A RID: 2922 RVA: 0x0001D602 File Offset: 0x0001B802
			public CustomSingletonId(object concreteIdentifier, string resourcePath)
			{
				Assert.IsNotNull(resourcePath);
				this.ConcreteIdentifier = concreteIdentifier;
				this.ResourcePath = resourcePath;
			}

			// Token: 0x06000B6B RID: 2923 RVA: 0x0001D61E File Offset: 0x0001B81E
			public override int GetHashCode()
			{
				return (17 * 29 + ((this.ConcreteIdentifier == null) ? 0 : this.ConcreteIdentifier.GetHashCode())) * 29 + this.ResourcePath.GetHashCode();
			}

			// Token: 0x06000B6C RID: 2924 RVA: 0x0001D64B File Offset: 0x0001B84B
			public override bool Equals(object other)
			{
				return other is SubContainerSingletonProviderCreatorByNewPrefabResource.CustomSingletonId && (SubContainerSingletonProviderCreatorByNewPrefabResource.CustomSingletonId)other == this;
			}

			// Token: 0x06000B6D RID: 2925 RVA: 0x0001D663 File Offset: 0x0001B863
			public bool Equals(SubContainerSingletonProviderCreatorByNewPrefabResource.CustomSingletonId that)
			{
				return this == that;
			}

			// Token: 0x06000B6E RID: 2926 RVA: 0x0001D66C File Offset: 0x0001B86C
			public static bool operator ==(SubContainerSingletonProviderCreatorByNewPrefabResource.CustomSingletonId left, SubContainerSingletonProviderCreatorByNewPrefabResource.CustomSingletonId right)
			{
				return object.Equals(left.ResourcePath, right.ResourcePath) && object.Equals(left.ConcreteIdentifier, right.ConcreteIdentifier);
			}

			// Token: 0x06000B6F RID: 2927 RVA: 0x0001D694 File Offset: 0x0001B894
			public static bool operator !=(SubContainerSingletonProviderCreatorByNewPrefabResource.CustomSingletonId left, SubContainerSingletonProviderCreatorByNewPrefabResource.CustomSingletonId right)
			{
				return !left.Equals(right);
			}

			// Token: 0x040004E9 RID: 1257
			public readonly object ConcreteIdentifier;

			// Token: 0x040004EA RID: 1258
			public readonly string ResourcePath;
		}

		// Token: 0x0200026B RID: 619
		private class CreatorInfo
		{
			// Token: 0x06000B70 RID: 2928 RVA: 0x0001D6A0 File Offset: 0x0001B8A0
			public CreatorInfo(GameObjectCreationParameters creationParameters, ISubContainerCreator creator)
			{
				this.GameObjectCreationParameters = creationParameters;
				this.Creator = creator;
			}

			// Token: 0x17000168 RID: 360
			// (get) Token: 0x06000B71 RID: 2929 RVA: 0x0001D6B6 File Offset: 0x0001B8B6
			// (set) Token: 0x06000B72 RID: 2930 RVA: 0x0001D6BE File Offset: 0x0001B8BE
			public GameObjectCreationParameters GameObjectCreationParameters { get; private set; }

			// Token: 0x17000169 RID: 361
			// (get) Token: 0x06000B73 RID: 2931 RVA: 0x0001D6C7 File Offset: 0x0001B8C7
			// (set) Token: 0x06000B74 RID: 2932 RVA: 0x0001D6CF File Offset: 0x0001B8CF
			public ISubContainerCreator Creator { get; private set; }
		}
	}
}
