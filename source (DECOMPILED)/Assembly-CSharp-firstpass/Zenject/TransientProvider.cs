using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200011D RID: 285
	public class TransientProvider : IProvider
	{
		// Token: 0x06000649 RID: 1609 RVA: 0x00010C44 File Offset: 0x0000EE44
		public TransientProvider(Type concreteType, DiContainer container, List<TypeValuePair> extraArguments, object concreteIdentifier, string bindingContext)
		{
			Assert.That(!concreteType.IsAbstract(), "Expected non-abstract type for given binding but instead found type '{0}'{1}", concreteType, (bindingContext == null) ? "" : " when binding '{0}'".Fmt(new object[] { bindingContext }));
			this._container = container;
			this._concreteType = concreteType;
			this._concreteIdentifier = concreteIdentifier;
			this._extraArguments = extraArguments;
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00010CA8 File Offset: 0x0000EEA8
		public TransientProvider(Type concreteType, DiContainer container, List<TypeValuePair> extraArguments)
			: this(concreteType, container, extraArguments, null, null)
		{
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00010CB5 File Offset: 0x0000EEB5
		public TransientProvider(Type concreteType, DiContainer container)
			: this(concreteType, container, new List<TypeValuePair>())
		{
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00010CC4 File Offset: 0x0000EEC4
		public Type GetInstanceType(InjectContext context)
		{
			return this._concreteType;
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00010CCC File Offset: 0x0000EECC
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsNotNull(context);
			bool flag = false;
			Type instanceType = this.GetTypeToCreate(context.MemberType);
			InjectArgs injectArgs = new InjectArgs
			{
				ExtraArgs = this._extraArguments.Concat<TypeValuePair>(args).ToList<TypeValuePair>(),
				Context = context,
				ConcreteIdentifier = this._concreteIdentifier
			};
			object instance = this._container.InstantiateExplicit(instanceType, flag, injectArgs);
			yield return new List<object> { instance };
			this._container.InjectExplicit(instance, instanceType, injectArgs);
			yield break;
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00010CE9 File Offset: 0x0000EEE9
		private Type GetTypeToCreate(Type contractType)
		{
			return ProviderUtil.GetTypeToInstantiate(contractType, this._concreteType);
		}

		// Token: 0x0400017D RID: 381
		private readonly DiContainer _container;

		// Token: 0x0400017E RID: 382
		private readonly Type _concreteType;

		// Token: 0x0400017F RID: 383
		private readonly object _concreteIdentifier;

		// Token: 0x04000180 RID: 384
		private readonly List<TypeValuePair> _extraArguments;
	}
}
