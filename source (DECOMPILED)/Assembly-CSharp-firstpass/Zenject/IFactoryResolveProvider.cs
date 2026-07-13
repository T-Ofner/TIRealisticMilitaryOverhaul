using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000DF RID: 223
	public class IFactoryResolveProvider<TValue> : IProvider
	{
		// Token: 0x06000592 RID: 1426 RVA: 0x0000EEF6 File Offset: 0x0000D0F6
		public IFactoryResolveProvider(DiContainer container, object subIdentifier)
		{
			this._subIdentifier = subIdentifier;
			this._container = container;
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0000EF0C File Offset: 0x0000D10C
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TValue);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0000EF18 File Offset: 0x0000D118
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEmpty<TypeValuePair>(args);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
			IFactory<TValue> factory = this._container.ResolveId<IFactory<TValue>>(this._subIdentifier);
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
				yield return new List<object> { factory.Create() };
			}
			yield break;
		}

		// Token: 0x040000EE RID: 238
		private readonly object _subIdentifier;

		// Token: 0x040000EF RID: 239
		private readonly DiContainer _container;
	}
}
