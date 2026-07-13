using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000ED RID: 237
	public class MethodProviderWithContainer<TParam1, TValue> : IProvider
	{
		// Token: 0x060005BF RID: 1471 RVA: 0x0000F2E4 File Offset: 0x0000D4E4
		public MethodProviderWithContainer(Func<DiContainer, TParam1, TValue> method)
		{
			this._method = method;
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0000F2F3 File Offset: 0x0000D4F3
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TValue);
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0000F2FF File Offset: 0x0000D4FF
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEqual(args.Count, 1);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
			Assert.That(args[0].Type.DerivesFromOrEqual(typeof(TParam1)));
			if (context.Container.IsValidating)
			{
				yield return new List<object>
				{
					new ValidationMarker(typeof(TValue))
				};
			}
			else
			{
				yield return new List<object> { this._method(context.Container, (TParam1)((object)args[0].Value)) };
			}
			yield break;
		}

		// Token: 0x04000105 RID: 261
		private readonly Func<DiContainer, TParam1, TValue> _method;
	}
}
