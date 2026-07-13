using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x020000E9 RID: 233
	public class MethodProviderMultiple<TReturn> : IProvider
	{
		// Token: 0x060005B3 RID: 1459 RVA: 0x0000F1FA File Offset: 0x0000D3FA
		public MethodProviderMultiple(Func<InjectContext, IEnumerable<TReturn>> method, DiContainer container)
		{
			this._container = container;
			this._method = method;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0000F210 File Offset: 0x0000D410
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TReturn);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0000F21C File Offset: 0x0000D41C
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
				IEnumerable<TReturn> enumerable = this._method(context);
				if (enumerable == null)
				{
					throw Assert.CreateException("Method '{0}' returned null when list was expected. Object graph: {1}", new object[]
					{
						this._method.ToDebugString<InjectContext, IEnumerable<TReturn>>(),
						context.GetObjectGraphString()
					});
				}
				yield return enumerable.Cast<object>().ToList<object>();
			}
			yield break;
		}

		// Token: 0x040000FF RID: 255
		private readonly DiContainer _container;

		// Token: 0x04000100 RID: 256
		private readonly Func<InjectContext, IEnumerable<TReturn>> _method;
	}
}
