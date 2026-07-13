using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000DB RID: 219
	public class FactoryProvider<TParam1, TParam2, TParam3, TParam4, TParam5, TValue, TFactory> : FactoryProviderBase<TValue, TFactory> where TFactory : IFactory<TParam1, TParam2, TParam3, TParam4, TParam5, TValue>
	{
		// Token: 0x06000586 RID: 1414 RVA: 0x0000EDFA File Offset: 0x0000CFFA
		public FactoryProvider(DiContainer container, List<TypeValuePair> factoryArgs)
			: base(container, factoryArgs)
		{
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0000EE04 File Offset: 0x0000D004
		public override IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEqual(args.Count, 5);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			Assert.That(args[1].Type.DerivesFromOrEqual<TParam2>());
			Assert.That(args[2].Type.DerivesFromOrEqual<TParam3>());
			Assert.That(args[3].Type.DerivesFromOrEqual<TParam4>());
			Assert.That(args[4].Type.DerivesFromOrEqual<TParam5>());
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
				list.Add(tfactory.Create((TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value), (TParam3)((object)args[2].Value), (TParam4)((object)args[3].Value), (TParam5)((object)args[4].Value)));
				yield return list;
			}
			yield break;
		}
	}
}
