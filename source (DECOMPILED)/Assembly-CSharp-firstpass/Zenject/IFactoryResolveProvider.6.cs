using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000E4 RID: 228
	public class IFactoryResolveProvider<TParam1, TParam2, TParam3, TParam4, TParam5, TValue> : IProvider
	{
		// Token: 0x060005A1 RID: 1441 RVA: 0x0000F031 File Offset: 0x0000D231
		public IFactoryResolveProvider(DiContainer container, object subIdentifier)
		{
			this._subIdentifier = subIdentifier;
			this._container = container;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0000F047 File Offset: 0x0000D247
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TValue);
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0000F053 File Offset: 0x0000D253
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEqual(args.Count, 5);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			Assert.That(args[1].Type.DerivesFromOrEqual<TParam2>());
			Assert.That(args[2].Type.DerivesFromOrEqual<TParam3>());
			Assert.That(args[3].Type.DerivesFromOrEqual<TParam4>());
			Assert.That(args[4].Type.DerivesFromOrEqual<TParam5>());
			IFactory<TParam1, TParam2, TParam3, TParam4, TParam5, TValue> factory = this._container.ResolveId<IFactory<TParam1, TParam2, TParam3, TParam4, TParam5, TValue>>(this._subIdentifier);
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
				yield return new List<object> { factory.Create((TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value), (TParam3)((object)args[2].Value), (TParam4)((object)args[3].Value), (TParam5)((object)args[4].Value)) };
			}
			yield break;
		}

		// Token: 0x040000F8 RID: 248
		private readonly object _subIdentifier;

		// Token: 0x040000F9 RID: 249
		private readonly DiContainer _container;
	}
}
