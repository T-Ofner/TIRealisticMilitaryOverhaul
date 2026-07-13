using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000D6 RID: 214
	public class FactoryProvider<TValue, TFactory> : FactoryProviderBase<TValue, TFactory> where TFactory : IFactory<TValue>
	{
		// Token: 0x0600057C RID: 1404 RVA: 0x0000ED37 File Offset: 0x0000CF37
		public FactoryProvider(DiContainer container, List<TypeValuePair> factoryArgs)
			: base(container, factoryArgs)
		{
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0000ED41 File Offset: 0x0000CF41
		public override IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEmpty<TypeValuePair>(args);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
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
				list.Add(tfactory.Create());
				yield return list;
			}
			yield break;
		}
	}
}
