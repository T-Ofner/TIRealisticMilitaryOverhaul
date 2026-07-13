using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000E8 RID: 232
	public class MethodProvider<TReturn> : IProvider
	{
		// Token: 0x060005B0 RID: 1456 RVA: 0x0000F1BB File Offset: 0x0000D3BB
		public MethodProvider(Func<InjectContext, TReturn> method, DiContainer container)
		{
			this._container = container;
			this._method = method;
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0000F1D1 File Offset: 0x0000D3D1
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TReturn);
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0000F1DD File Offset: 0x0000D3DD
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEmpty<TypeValuePair>(args);
			Assert.IsNotNull(context);
			Assert.That(typeof(TReturn).DerivesFromOrEqual(context.MemberType));
			if (this._container.IsValidating && !DiContainer.CanCreateOrInjectDuringValidation(context.MemberType))
			{
				yield return new List<object>
				{
					new ValidationMarker(typeof(TReturn))
				};
			}
			else
			{
				yield return new List<object> { this._method(context) };
			}
			yield break;
		}

		// Token: 0x040000FD RID: 253
		private readonly DiContainer _container;

		// Token: 0x040000FE RID: 254
		private readonly Func<InjectContext, TReturn> _method;
	}
}
