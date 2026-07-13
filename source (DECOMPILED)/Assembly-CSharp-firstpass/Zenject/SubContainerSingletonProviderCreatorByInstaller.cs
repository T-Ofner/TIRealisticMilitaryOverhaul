using System;
using System.Collections.Generic;

namespace Zenject
{
	// Token: 0x02000105 RID: 261
	public class SubContainerSingletonProviderCreatorByInstaller
	{
		// Token: 0x06000614 RID: 1556 RVA: 0x0000FCE4 File Offset: 0x0000DEE4
		public SubContainerSingletonProviderCreatorByInstaller(DiContainer container, SingletonMarkRegistry markRegistry)
		{
			this._markRegistry = markRegistry;
			this._container = container;
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0000FD08 File Offset: 0x0000DF08
		public IProvider CreateProvider(Type resultType, object concreteIdentifier, Type installerType, object identifier)
		{
			this._markRegistry.MarkSingleton(resultType, concreteIdentifier, SingletonTypes.FromSubContainerInstaller);
			SubContainerSingletonProviderCreatorByInstaller.InstallerSingletonId installerSingletonId = new SubContainerSingletonProviderCreatorByInstaller.InstallerSingletonId(concreteIdentifier, installerType);
			ISubContainerCreator subContainerCreator;
			if (!this._subContainerCreators.TryGetValue(installerSingletonId, out subContainerCreator))
			{
				subContainerCreator = new SubContainerCreatorCached(new SubContainerCreatorByInstaller(this._container, installerType));
				this._subContainerCreators.Add(installerSingletonId, subContainerCreator);
			}
			return new SubContainerDependencyProvider(resultType, identifier, subContainerCreator);
		}

		// Token: 0x0400014A RID: 330
		private readonly SingletonMarkRegistry _markRegistry;

		// Token: 0x0400014B RID: 331
		private readonly DiContainer _container;

		// Token: 0x0400014C RID: 332
		private readonly Dictionary<SubContainerSingletonProviderCreatorByInstaller.InstallerSingletonId, ISubContainerCreator> _subContainerCreators = new Dictionary<SubContainerSingletonProviderCreatorByInstaller.InstallerSingletonId, ISubContainerCreator>();

		// Token: 0x02000266 RID: 614
		private class InstallerSingletonId : IEquatable<SubContainerSingletonProviderCreatorByInstaller.InstallerSingletonId>
		{
			// Token: 0x06000B53 RID: 2899 RVA: 0x0001D392 File Offset: 0x0001B592
			public InstallerSingletonId(object concreteIdentifier, Type installerType)
			{
				this.ConcreteIdentifier = concreteIdentifier;
				this.InstallerType = installerType;
			}

			// Token: 0x06000B54 RID: 2900 RVA: 0x0001D3A8 File Offset: 0x0001B5A8
			public override int GetHashCode()
			{
				return (17 * 29 + ((this.ConcreteIdentifier == null) ? 0 : this.ConcreteIdentifier.GetHashCode())) * 29 + this.InstallerType.GetHashCode();
			}

			// Token: 0x06000B55 RID: 2901 RVA: 0x0001D3D5 File Offset: 0x0001B5D5
			public override bool Equals(object other)
			{
				return other is SubContainerSingletonProviderCreatorByInstaller.InstallerSingletonId && (SubContainerSingletonProviderCreatorByInstaller.InstallerSingletonId)other == this;
			}

			// Token: 0x06000B56 RID: 2902 RVA: 0x0001D3ED File Offset: 0x0001B5ED
			public bool Equals(SubContainerSingletonProviderCreatorByInstaller.InstallerSingletonId that)
			{
				return this == that;
			}

			// Token: 0x06000B57 RID: 2903 RVA: 0x0001D3F6 File Offset: 0x0001B5F6
			public static bool operator ==(SubContainerSingletonProviderCreatorByInstaller.InstallerSingletonId left, SubContainerSingletonProviderCreatorByInstaller.InstallerSingletonId right)
			{
				return object.Equals(left.InstallerType, right.InstallerType) && object.Equals(left.ConcreteIdentifier, right.ConcreteIdentifier);
			}

			// Token: 0x06000B58 RID: 2904 RVA: 0x0001D41E File Offset: 0x0001B61E
			public static bool operator !=(SubContainerSingletonProviderCreatorByInstaller.InstallerSingletonId left, SubContainerSingletonProviderCreatorByInstaller.InstallerSingletonId right)
			{
				return !left.Equals(right);
			}

			// Token: 0x040004E1 RID: 1249
			public readonly object ConcreteIdentifier;

			// Token: 0x040004E2 RID: 1250
			public readonly Type InstallerType;
		}
	}
}
