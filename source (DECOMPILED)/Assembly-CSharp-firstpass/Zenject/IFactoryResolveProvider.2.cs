using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000E0 RID: 224
	public class IFactoryResolveProvider<TParam1, TValue> : IProvider
	{
		// Token: 0x06000595 RID: 1429 RVA: 0x0000EF35 File Offset: 0x0000D135
		public IFactoryResolveProvider(DiContainer container, object subIdentifier)
		{
			this._subIdentifier = subIdentifier;
			this._container = container;
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0000EF4B File Offset: 0x0000D14B
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TValue);
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0000EF57 File Offset: 0x0000D157
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEqual(args.Count, 1);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			IFactory<TParam1, TValue> factory = this._container.ResolveId<IFactory<TParam1, TValue>>(this._subIdentifier);
			if (this._container.IsValidating)
			{
				if (factory is IValidatable)
				{
					((IValidatable)factory).Validate();
				}
				yield return new List<object>
				{
					new ValidationMarker(typeof(TValue))
				};
			}
			else
			{
				yield return new List<object> { factory.Create((TParam1)((object)args[0].Value)) };
			}
			yield break;
		}

		// Token: 0x040000F0 RID: 240
		private readonly object _subIdentifier;

		// Token: 0x040000F1 RID: 241
		private readonly DiContainer _container;
	}
}
