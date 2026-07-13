using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000E2 RID: 226
	public class IFactoryResolveProvider<TParam1, TParam2, TParam3, TValue> : IProvider
	{
		// Token: 0x0600059B RID: 1435 RVA: 0x0000EFB3 File Offset: 0x0000D1B3
		public IFactoryResolveProvider(DiContainer container, object subIdentifier)
		{
			this._subIdentifier = subIdentifier;
			this._container = container;
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0000EFC9 File Offset: 0x0000D1C9
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TValue);
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0000EFD5 File Offset: 0x0000D1D5
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEqual(args.Count, 3);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			Assert.That(args[1].Type.DerivesFromOrEqual<TParam2>());
			Assert.That(args[2].Type.DerivesFromOrEqual<TParam3>());
			IFactory<TParam1, TParam2, TParam3, TValue> factory = this._container.ResolveId<IFactory<TParam1, TParam2, TParam3, TValue>>(this._subIdentifier);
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
				yield return new List<object> { factory.Create((TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value), (TParam3)((object)args[2].Value)) };
			}
			yield break;
		}

		// Token: 0x040000F4 RID: 244
		private readonly object _subIdentifier;

		// Token: 0x040000F5 RID: 245
		private readonly DiContainer _container;
	}
}
