using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000EB RID: 235
	public class MethodProviderUntyped : IProvider
	{
		// Token: 0x060005B9 RID: 1465 RVA: 0x0000F271 File Offset: 0x0000D471
		public MethodProviderUntyped(Func<InjectContext, object> method, DiContainer container)
		{
			this._container = container;
			this._method = method;
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0000F287 File Offset: 0x0000D487
		public Type GetInstanceType(InjectContext context)
		{
			return context.MemberType;
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0000F28F File Offset: 0x0000D48F
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEmpty<TypeValuePair>(args);
			Assert.IsNotNull(context);
			if (this._container.IsValidating && !DiContainer.CanCreateOrInjectDuringValidation(context.MemberType))
			{
				yield return new List<object>
				{
					new ValidationMarker(context.MemberType)
				};
			}
			else
			{
				object obj = this._method(context);
				if (obj == null)
				{
					Assert.That(context.MemberType.IsPrimitive, "Invalid value returned from FromMethod.  Expected non-null.");
				}
				else
				{
					Assert.That(obj.GetType().DerivesFromOrEqual(context.MemberType));
				}
				yield return new List<object> { obj };
			}
			yield break;
		}

		// Token: 0x04000102 RID: 258
		private readonly DiContainer _container;

		// Token: 0x04000103 RID: 259
		private readonly Func<InjectContext, object> _method;
	}
}
