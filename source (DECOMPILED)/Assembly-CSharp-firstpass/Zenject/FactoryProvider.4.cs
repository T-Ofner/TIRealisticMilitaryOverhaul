using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000D9 RID: 217
	public class FactoryProvider<TParam1, TParam2, TParam3, TValue, TFactory> : FactoryProviderBase<TValue, TFactory> where TFactory : IFactory<TParam1, TParam2, TParam3, TValue>
	{
		// Token: 0x06000582 RID: 1410 RVA: 0x0000EDAC File Offset: 0x0000CFAC
		public FactoryProvider(DiContainer container, List<TypeValuePair> factoryArgs)
			: base(container, factoryArgs)
		{
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0000EDB6 File Offset: 0x0000CFB6
		public override IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEqual(args.Count, 3);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
			Assert.That(args[1].Type.DerivesFromOrEqual<TParam2>());
			Assert.That(args[2].Type.DerivesFromOrEqual<TParam3>());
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
				list.Add(tfactory.Create((TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value), (TParam3)((object)args[2].Value)));
				yield return list;
			}
			yield break;
		}
	}
}
