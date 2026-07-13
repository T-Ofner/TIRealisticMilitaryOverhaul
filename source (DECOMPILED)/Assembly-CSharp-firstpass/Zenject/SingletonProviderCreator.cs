using System;
using System.Collections.Generic;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000101 RID: 257
	public class SingletonProviderCreator
	{
		// Token: 0x06000600 RID: 1536 RVA: 0x0000F95C File Offset: 0x0000DB5C
		public SingletonProviderCreator(DiContainer container, SingletonMarkRegistry markRegistry)
		{
			this._standardProviderCreator = new StandardSingletonProviderCreator(container, markRegistry);
			this._subContainerMethodProviderCreator = new SubContainerSingletonProviderCreatorByMethod(container, markRegistry);
			this._subContainerInstallerProviderCreator = new SubContainerSingletonProviderCreatorByInstaller(container, markRegistry);
			this._subContainerPrefabProviderCreator = new SubContainerSingletonProviderCreatorByNewPrefab(container, markRegistry);
			this._subContainerPrefabResourceProviderCreator = new SubContainerSingletonProviderCreatorByNewPrefabResource(container, markRegistry);
			this._prefabProviderCreator = new PrefabSingletonProviderCreator(container, markRegistry);
			this._prefabResourceProviderCreator = new PrefabResourceSingletonProviderCreator(container, markRegistry);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0000F9CA File Offset: 0x0000DBCA
		public IProvider CreateProviderStandard(StandardSingletonDeclaration dec, Func<DiContainer, Type, IProvider> providerCreator)
		{
			return this._standardProviderCreator.GetOrCreateProvider(dec, providerCreator);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0000F9D9 File Offset: 0x0000DBD9
		public IProvider CreateProviderForSubContainerMethod(Type resultType, object concreteIdentifier, Action<DiContainer> installMethod, object identifier)
		{
			return this._subContainerMethodProviderCreator.CreateProvider(resultType, concreteIdentifier, installMethod, identifier);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0000F9EB File Offset: 0x0000DBEB
		public IProvider CreateProviderForSubContainerInstaller(Type resultType, object concreteIdentifier, Type installerType, object identifier)
		{
			return this._subContainerInstallerProviderCreator.CreateProvider(resultType, concreteIdentifier, installerType, identifier);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0000F9FD File Offset: 0x0000DBFD
		public IProvider CreateProviderForPrefab(global::UnityEngine.Object prefab, Type resultType, GameObjectCreationParameters gameObjectBindInfo, List<TypeValuePair> extraArguments, object concreteIdentifier, Func<Type, IPrefabInstantiator, IProvider> providerFactory)
		{
			return this._prefabProviderCreator.CreateProvider(prefab, resultType, gameObjectBindInfo, extraArguments, concreteIdentifier, providerFactory);
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0000FA13 File Offset: 0x0000DC13
		public IProvider CreateProviderForPrefabResource(string resourcePath, Type resultType, GameObjectCreationParameters gameObjectBindInfo, List<TypeValuePair> extraArguments, object concreteIdentifier, Func<Type, IPrefabInstantiator, IProvider> providerFactory)
		{
			return this._prefabResourceProviderCreator.CreateProvider(resourcePath, resultType, gameObjectBindInfo, extraArguments, concreteIdentifier, providerFactory);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0000FA29 File Offset: 0x0000DC29
		public IProvider CreateProviderForSubContainerPrefab(Type resultType, object concreteIdentifier, GameObjectCreationParameters gameObjectBindInfo, global::UnityEngine.Object prefab, object identifier)
		{
			return this._subContainerPrefabProviderCreator.CreateProvider(resultType, concreteIdentifier, prefab, identifier, gameObjectBindInfo);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0000FA3D File Offset: 0x0000DC3D
		public IProvider CreateProviderForSubContainerPrefabResource(Type resultType, object concreteIdentifier, GameObjectCreationParameters gameObjectBindInfo, string resourcePath, object identifier)
		{
			return this._subContainerPrefabResourceProviderCreator.CreateProvider(resultType, concreteIdentifier, resourcePath, identifier, gameObjectBindInfo);
		}

		// Token: 0x04000129 RID: 297
		private readonly StandardSingletonProviderCreator _standardProviderCreator;

		// Token: 0x0400012A RID: 298
		private readonly SubContainerSingletonProviderCreatorByMethod _subContainerMethodProviderCreator;

		// Token: 0x0400012B RID: 299
		private readonly SubContainerSingletonProviderCreatorByInstaller _subContainerInstallerProviderCreator;

		// Token: 0x0400012C RID: 300
		private readonly SubContainerSingletonProviderCreatorByNewPrefab _subContainerPrefabProviderCreator;

		// Token: 0x0400012D RID: 301
		private readonly SubContainerSingletonProviderCreatorByNewPrefabResource _subContainerPrefabResourceProviderCreator;

		// Token: 0x0400012E RID: 302
		private readonly PrefabSingletonProviderCreator _prefabProviderCreator;

		// Token: 0x0400012F RID: 303
		private readonly PrefabResourceSingletonProviderCreator _prefabResourceProviderCreator;
	}
}
