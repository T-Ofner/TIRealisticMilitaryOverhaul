using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000106 RID: 262
	public class SubContainerSingletonProviderCreatorByMethod
	{
		// Token: 0x06000616 RID: 1558 RVA: 0x0000FD63 File Offset: 0x0000DF63
		public SubContainerSingletonProviderCreatorByMethod(DiContainer container, SingletonMarkRegistry markRegistry)
		{
			this._markRegistry = markRegistry;
			this._container = container;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x0000FD84 File Offset: 0x0000DF84
		public IProvider CreateProvider(Type resultType, object concreteIdentifier, Action<DiContainer> installMethod, object identifier)
		{
			this._markRegistry.MarkSingleton(new SingletonId(resultType, concreteIdentifier), SingletonTypes.FromSubContainerMethod);
			SubContainerSingletonProviderCreatorByMethod.MethodSingletonId methodSingletonId = new SubContainerSingletonProviderCreatorByMethod.MethodSingletonId(concreteIdentifier, installMethod);
			ISubContainerCreator subContainerCreator;
			if (!this._subContainerCreators.TryGetValue(methodSingletonId, out subContainerCreator))
			{
				subContainerCreator = new SubContainerCreatorCached(new SubContainerCreatorByMethod(this._container, installMethod));
				this._subContainerCreators.Add(methodSingletonId, subContainerCreator);
			}
			return new SubContainerDependencyProvider(resultType, identifier, subContainerCreator);
		}

		// Token: 0x0400014D RID: 333
		private readonly SingletonMarkRegistry _markRegistry;

		// Token: 0x0400014E RID: 334
		private readonly DiContainer _container;

		// Token: 0x0400014F RID: 335
		private readonly Dictionary<SubContainerSingletonProviderCreatorByMethod.MethodSingletonId, ISubContainerCreator> _subContainerCreators = new Dictionary<SubContainerSingletonProviderCreatorByMethod.MethodSingletonId, ISubContainerCreator>();

		// Token: 0x02000267 RID: 615
		private class MethodSingletonId : IEquatable<SubContainerSingletonProviderCreatorByMethod.MethodSingletonId>
		{
			// Token: 0x06000B59 RID: 2905 RVA: 0x0001D42A File Offset: 0x0001B62A
			public MethodSingletonId(object concreteIdentifier, Delegate installerMethod)
			{
				this.ConcreteIdentifier = concreteIdentifier;
				this.InstallerDelegate = installerMethod;
			}

			// Token: 0x06000B5A RID: 2906 RVA: 0x0001D440 File Offset: 0x0001B640
			public override int GetHashCode()
			{
				int num = 17 * 29 + ((this.ConcreteIdentifier == null) ? 0 : this.ConcreteIdentifier.GetHashCode());
				object target = this.InstallerDelegate.Target;
				return (num * 29 + ((target == null) ? 0 : target.GetHashCode())) * 29 + this.InstallerDelegate.Method().GetHashCode();
			}

			// Token: 0x06000B5B RID: 2907 RVA: 0x0001D499 File Offset: 0x0001B699
			public override bool Equals(object other)
			{
				return other is SubContainerSingletonProviderCreatorByMethod.MethodSingletonId && (SubContainerSingletonProviderCreatorByMethod.MethodSingletonId)other == this;
			}

			// Token: 0x06000B5C RID: 2908 RVA: 0x0001D4B1 File Offset: 0x0001B6B1
			public bool Equals(SubContainerSingletonProviderCreatorByMethod.MethodSingletonId that)
			{
				return this == that;
			}

			// Token: 0x06000B5D RID: 2909 RVA: 0x0001D4BC File Offset: 0x0001B6BC
			public static bool operator ==(SubContainerSingletonProviderCreatorByMethod.MethodSingletonId left, SubContainerSingletonProviderCreatorByMethod.MethodSingletonId right)
			{
				return object.Equals(left.InstallerDelegate.Target, right.InstallerDelegate.Target) && object.Equals(left.InstallerDelegate.Method(), right.InstallerDelegate.Method()) && object.Equals(left.ConcreteIdentifier, right.ConcreteIdentifier);
			}

			// Token: 0x06000B5E RID: 2910 RVA: 0x0001D516 File Offset: 0x0001B716
			public static bool operator !=(SubContainerSingletonProviderCreatorByMethod.MethodSingletonId left, SubContainerSingletonProviderCreatorByMethod.MethodSingletonId right)
			{
				return !left.Equals(right);
			}

			// Token: 0x040004E3 RID: 1251
			public readonly object ConcreteIdentifier;

			// Token: 0x040004E4 RID: 1252
			public readonly Delegate InstallerDelegate;
		}
	}
}
