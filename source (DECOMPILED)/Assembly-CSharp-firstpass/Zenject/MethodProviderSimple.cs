using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000EA RID: 234
	public class MethodProviderSimple<TReturn> : IProvider
	{
		// Token: 0x060005B6 RID: 1462 RVA: 0x0000F239 File Offset: 0x0000D439
		public MethodProviderSimple(Func<TReturn> method)
		{
			this._method = method;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0000F248 File Offset: 0x0000D448
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TReturn);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0000F254 File Offset: 0x0000D454
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEmpty<TypeValuePair>(args);
			Assert.IsNotNull(context);
			Assert.That(typeof(TReturn).DerivesFromOrEqual(context.MemberType));
			yield return new List<object> { this._method() };
			yield break;
		}

		// Token: 0x04000101 RID: 257
		private readonly Func<TReturn> _method;
	}
}
