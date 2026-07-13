using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000EF RID: 239
	public class MethodProviderWithContainer<TParam1, TParam2, TParam3, TValue> : IProvider
	{
		// Token: 0x060005C5 RID: 1477 RVA: 0x0000F354 File Offset: 0x0000D554
		public MethodProviderWithContainer(Func<DiContainer, TParam1, TParam2, TParam3, TValue> method)
		{
			this._method = method;
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0000F363 File Offset: 0x0000D563
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TValue);
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0000F36F File Offset: 0x0000D56F
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEqual(args.Count, 3);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
			Assert.That(args[0].Type.DerivesFromOrEqual(typeof(TParam1)));
			Assert.That(args[1].Type.DerivesFromOrEqual(typeof(TParam2)));
			Assert.That(args[2].Type.DerivesFromOrEqual(typeof(TParam3)));
			if (context.Container.IsValidating)
			{
				yield return new List<object>
				{
					new ValidationMarker(typeof(TValue))
				};
			}
			else
			{
				yield return new List<object> { this._method(context.Container, (TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value), (TParam3)((object)args[2].Value)) };
			}
			yield break;
		}

		// Token: 0x04000107 RID: 263
		private readonly Func<DiContainer, TParam1, TParam2, TParam3, TValue> _method;
	}
}
