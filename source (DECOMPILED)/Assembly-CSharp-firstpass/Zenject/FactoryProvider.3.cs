using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000D8 RID: 216
	public class FactoryProvider<TParam1, TParam2, TValue, TFactory> : FactoryProviderBase<TValue, TFactory> where TFactory : IFactory<TParam1, TParam2, TValue>
	{
		// Token: 0x06000580 RID: 1408 RVA: 0x0000ED85 File Offset: 0x0000CF85
		public FactoryProvider(DiContainer container, List<TypeValuePair> factoryArgs)
			: base(container, factoryArgs)
		{
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0000ED8F File Offset: 0x0000CF8F
		public override IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEqual(args.Count, 2);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			Assert.That(args[1].Type.DerivesFromOrEqual<TParam2>());
			object obj = base.CreateFactory();
			if (base.Container.IsValidating)
			{
				if (obj is IValidatable)
				{
					((IValidatable)obj).Validate();
				}
				yield return new List<object>
				{
					new ValidationMarker(typeof(TValue))
				};
			}
			else
			{
				List<object> list = new List<object>();
				TFactory tfactory = (TFactory)((object)obj);
				list.Add(tfactory.Create((TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value)));
				yield return list;
			}
			yield break;
		}
	}
}
