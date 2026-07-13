using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000EE RID: 238
	public class MethodProviderWithContainer<TParam1, TParam2, TValue> : IProvider
	{
		// Token: 0x060005C2 RID: 1474 RVA: 0x0000F31C File Offset: 0x0000D51C
		public MethodProviderWithContainer(Func<DiContainer, TParam1, TParam2, TValue> method)
		{
			this._method = method;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0000F32B File Offset: 0x0000D52B
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TValue);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0000F337 File Offset: 0x0000D537
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEqual(args.Count, 2);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
			Assert.That(args[0].Type.DerivesFromOrEqual(typeof(TParam1)));
			Assert.That(args[1].Type.DerivesFromOrEqual(typeof(TParam2)));
			if (context.Container.IsValidating)
			{
				yield return new List<object>
				{
					new ValidationMarker(typeof(TValue))
				};
			}
			else
			{
				yield return new List<object> { this._method(context.Container, (TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value)) };
			}
			yield break;
		}

		// Token: 0x04000106 RID: 262
		private readonly Func<DiContainer, TParam1, TParam2, TValue> _method;
	}
}
