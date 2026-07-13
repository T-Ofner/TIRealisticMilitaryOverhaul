using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000D7 RID: 215
	public class FactoryProvider<TParam1, TValue, TFactory> : FactoryProviderBase<TValue, TFactory> where TFactory : IFactory<TParam1, TValue>
	{
		// Token: 0x0600057E RID: 1406 RVA: 0x0000ED5E File Offset: 0x0000CF5E
		public FactoryProvider(DiContainer container, List<TypeValuePair> factoryArgs)
			: base(container, factoryArgs)
		{
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0000ED68 File Offset: 0x0000CF68
		public override IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEqual(args.Count, 1);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
			Assert.That(args[0].Type.DerivesFromOrEqual<TParam1>());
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
				list.Add(tfactory.Create((TParam1)((object)args[0].Value)));
				yield return list;
			}
			yield break;
		}
	}
}
