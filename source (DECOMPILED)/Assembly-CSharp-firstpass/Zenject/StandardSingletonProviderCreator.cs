using System;
using System.Collections.Generic;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x02000104 RID: 260
	public class StandardSingletonProviderCreator
	{
		// Token: 0x06000612 RID: 1554 RVA: 0x0000FACE File Offset: 0x0000DCCE
		public StandardSingletonProviderCreator(DiContainer container, SingletonMarkRegistry markRegistry)
		{
			this._markRegistry = markRegistry;
			this._container = container;
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x0000FAF0 File Offset: 0x0000DCF0
		public IProvider GetOrCreateProvider(StandardSingletonDeclaration dec, Func<DiContainer, Type, IProvider> providerCreator)
		{
			Assert.IsNotEqual(dec.Type, SingletonTypes.FromSubContainerInstaller);
			Assert.IsNotEqual(dec.Type, SingletonTypes.FromSubContainerMethod);
			Assert.IsNotEqual(dec.Type, SingletonTypes.FromSubContainerPrefab);
			Assert.IsNotEqual(dec.Type, SingletonTypes.FromSubContainerPrefabResource);
			this._markRegistry.MarkSingleton(dec.Id, dec.Type);
			StandardSingletonProviderCreator.ProviderInfo providerInfo;
			if (this._providerMap.TryGetValue(dec.Id, out providerInfo))
			{
				Assert.That(providerInfo.Type == dec.Type, "Cannot use both '{0}' and '{1}' for the same dec.Type/ConcreteIdentifier!", providerInfo.Type, dec.Type);
				Assert.That(providerInfo.Arguments.Count == dec.Arguments.Count, "Invalid use of binding '{0}'.  Ambiguous set of creation properties found (argument length mismatch)", dec.Type);
				foreach (ValuePair<TypeValuePair, TypeValuePair> valuePair in providerInfo.Arguments.Zipper<TypeValuePair, TypeValuePair>(dec.Arguments))
				{
					TypeValuePair first = valuePair.First;
					TypeValuePair second = valuePair.Second;
					Assert.That(first.Type == second.Type && object.Equals(first.Value, second.Value), "Invalid use of binding '{0}'.  Ambiguous set of creation properties found (argument value mismatch)", dec.Type);
				}
				Assert.That(object.Equals(providerInfo.SingletonSpecificId, dec.SpecificId), "Invalid use of binding '{0}'.  Found ambiguous set of creation properties.", dec.Type);
			}
			else
			{
				providerInfo = new StandardSingletonProviderCreator.ProviderInfo(dec.Type, new CachedProvider(providerCreator(this._container, dec.Id.ConcreteType)), dec.SpecificId, dec.Arguments);
				this._providerMap.Add(dec.Id, providerInfo);
			}
			return providerInfo.Provider;
		}

		// Token: 0x04000147 RID: 327
		private readonly SingletonMarkRegistry _markRegistry;

		// Token: 0x04000148 RID: 328
		private readonly Dictionary<SingletonId, StandardSingletonProviderCreator.ProviderInfo> _providerMap = new Dictionary<SingletonId, StandardSingletonProviderCreator.ProviderInfo>();

		// Token: 0x04000149 RID: 329
		private readonly DiContainer _container;

		// Token: 0x02000265 RID: 613
		public class ProviderInfo
		{
			// Token: 0x06000B4A RID: 2890 RVA: 0x0001D329 File Offset: 0x0001B529
			public ProviderInfo(SingletonTypes type, CachedProvider provider, object singletonSpecificId, List<TypeValuePair> arguments)
			{
				this.Type = type;
				this.Provider = provider;
				this.SingletonSpecificId = singletonSpecificId;
				this.Arguments = arguments;
			}

			// Token: 0x17000162 RID: 354
			// (get) Token: 0x06000B4B RID: 2891 RVA: 0x0001D34E File Offset: 0x0001B54E
			// (set) Token: 0x06000B4C RID: 2892 RVA: 0x0001D356 File Offset: 0x0001B556
			public List<TypeValuePair> Arguments { get; private set; }

			// Token: 0x17000163 RID: 355
			// (get) Token: 0x06000B4D RID: 2893 RVA: 0x0001D35F File Offset: 0x0001B55F
			// (set) Token: 0x06000B4E RID: 2894 RVA: 0x0001D367 File Offset: 0x0001B567
			public object SingletonSpecificId { get; private set; }

			// Token: 0x17000164 RID: 356
			// (get) Token: 0x06000B4F RID: 2895 RVA: 0x0001D370 File Offset: 0x0001B570
			// (set) Token: 0x06000B50 RID: 2896 RVA: 0x0001D378 File Offset: 0x0001B578
			public SingletonTypes Type { get; private set; }

			// Token: 0x17000165 RID: 357
			// (get) Token: 0x06000B51 RID: 2897 RVA: 0x0001D381 File Offset: 0x0001B581
			// (set) Token: 0x06000B52 RID: 2898 RVA: 0x0001D389 File Offset: 0x0001B589
			public CachedProvider Provider { get; private set; }
		}
	}
}
