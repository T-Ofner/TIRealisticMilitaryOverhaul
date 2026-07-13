using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000E1 RID: 225
	public class IFactoryResolveProvider<TParam1, TParam2, TValue> : IProvider
	{
		// Token: 0x06000598 RID: 1432 RVA: 0x0000EF74 File Offset: 0x0000D174
		public IFactoryResolveProvider(DiContainer container, object subIdentifier)
		{
			this._subIdentifier = subIdentifier;
			this._container = container;
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0000EF8A File Offset: 0x0000D18A
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TValue);
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0000EF96 File Offset: 0x0000D196
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEqual(args.Count, 2);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			Assert.That(args[1].Type.DerivesFromOrEqual<TParam2>());
			IFactory<TParam1, TParam2, TValue> factory = this._container.ResolveId<IFactory<TParam1, TParam2, TValue>>(this._subIdentifier);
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
				yield return new List<object> { factory.Create((TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value)) };
			}
			yield break;
		}

		// Token: 0x040000F2 RID: 242
		private readonly object _subIdentifier;

		// Token: 0x040000F3 RID: 243
		private readonly DiContainer _container;
	}
}
