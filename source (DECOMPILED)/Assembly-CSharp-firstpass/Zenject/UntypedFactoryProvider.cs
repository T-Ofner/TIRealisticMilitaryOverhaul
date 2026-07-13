using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200011E RID: 286
	public class UntypedFactoryProvider : IProvider
	{
		// Token: 0x0600064F RID: 1615 RVA: 0x00010CF8 File Offset: 0x0000EEF8
		public UntypedFactoryProvider(Type factoryType, DiContainer container, List<TypeValuePair> factoryArgs)
		{
			Assert.That(factoryType.DerivesFrom<IFactory>());
			this._concreteType = this.LookupConcreteType(factoryType);
			this._factoryType = factoryType;
			this._container = container;
			this._factoryArgs = factoryArgs;
			this._createMethod = (from x in factoryType.DeclaredInstanceMethods()
				where x.Name == "Create"
				select x).Single<MethodInfo>();
			Assert.That(this._createMethod.ReturnType == this._concreteType);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00010D88 File Offset: 0x0000EF88
		private Type LookupConcreteType(Type factoryType)
		{
			return (from x in factoryType.Interfaces()
				where x.Interfaces().OnlyOrDefault<Type>() == typeof(IFactory)
				select x).Single<Type>().GenericArguments().Last<Type>();
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00010DC3 File Offset: 0x0000EFC3
		public Type GetInstanceType(InjectContext context)
		{
			return this._concreteType;
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00010DCB File Offset: 0x0000EFCB
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			object obj = this._container.InstantiateExplicit(this._factoryType, this._factoryArgs);
			if (this._container.IsValidating)
			{
				if (obj is IValidatable)
				{
					((IValidatable)obj).Validate();
				}
				yield return new List<object>
				{
					new ValidationMarker(this._concreteType)
				};
			}
			else
			{
				object obj2 = this._createMethod.Invoke(obj, args.Select<TypeValuePair, object>((TypeValuePair x) => x.Value).ToArray<object>());
				yield return new List<object> { obj2 };
			}
			yield break;
		}

		// Token: 0x04000181 RID: 385
		private readonly List<TypeValuePair> _factoryArgs;

		// Token: 0x04000182 RID: 386
		private readonly DiContainer _container;

		// Token: 0x04000183 RID: 387
		private readonly Type _factoryType;

		// Token: 0x04000184 RID: 388
		private readonly Type _concreteType;

		// Token: 0x04000185 RID: 389
		private readonly MethodInfo _createMethod;
	}
}
