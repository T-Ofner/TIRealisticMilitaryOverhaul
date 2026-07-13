using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000EC RID: 236
	public class MethodProviderWithContainer<TValue> : IProvider
	{
		// Token: 0x060005BC RID: 1468 RVA: 0x0000F2AC File Offset: 0x0000D4AC
		public MethodProviderWithContainer(Func<DiContainer, TValue> method)
		{
			this._method = method;
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0000F2BB File Offset: 0x0000D4BB
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TValue);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0000F2C7 File Offset: 0x0000D4C7
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEmpty<TypeValuePair>(args);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
			if (context.Container.IsValidating)
			{
				yield return new List<object>
				{
					new ValidationMarker(typeof(TValue))
				};
			}
			else
			{
				yield return new List<object> { this._method(context.Container) };
			}
			yield break;
		}

		// Token: 0x04000104 RID: 260
		private readonly Func<DiContainer, TValue> _method;
	}
}
