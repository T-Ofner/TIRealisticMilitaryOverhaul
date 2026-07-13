using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000E3 RID: 227
	public class IFactoryResolveProvider<TParam1, TParam2, TParam3, TParam4, TValue> : IProvider
	{
		// Token: 0x0600059E RID: 1438 RVA: 0x0000EFF2 File Offset: 0x0000D1F2
		public IFactoryResolveProvider(DiContainer container, object subIdentifier)
		{
			this._subIdentifier = subIdentifier;
			this._container = container;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0000F008 File Offset: 0x0000D208
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TValue);
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0000F014 File Offset: 0x0000D214
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEqual(args.Count, 4);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			Assert.That(args[1].Type.DerivesFromOrEqual<TParam2>());
			Assert.That(args[2].Type.DerivesFromOrEqual<TParam3>());
			Assert.That(args[3].Type.DerivesFromOrEqual<TParam4>());
			IFactory<TParam1, TParam2, TParam3, TParam4, TValue> factory = this._container.ResolveId<IFactory<TParam1, TParam2, TParam3, TParam4, TValue>>(this._subIdentifier);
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
				yield return new List<object> { factory.Create((TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value), (TParam3)((object)args[2].Value), (TParam4)((object)args[3].Value)) };
			}
			yield break;
		}

		// Token: 0x040000F6 RID: 246
		private readonly object _subIdentifier;

		// Token: 0x040000F7 RID: 247
		private readonly DiContainer _container;
	}
}
