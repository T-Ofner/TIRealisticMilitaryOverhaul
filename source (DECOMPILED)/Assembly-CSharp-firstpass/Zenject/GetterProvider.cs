using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000DE RID: 222
	public class GetterProvider<TObj, TResult> : IProvider
	{
		// Token: 0x0600058E RID: 1422 RVA: 0x0000EE91 File Offset: 0x0000D091
		public GetterProvider(object identifier, Func<TObj, TResult> method, DiContainer container)
		{
			this._container = container;
			this._identifier = identifier;
			this._method = method;
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0000EEAE File Offset: 0x0000D0AE
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TResult);
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0000EEBA File Offset: 0x0000D0BA
		private InjectContext GetSubContext(InjectContext parent)
		{
			InjectContext injectContext = parent.CreateSubContext(typeof(TObj), this._identifier);
			injectContext.Optional = false;
			return injectContext;
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0000EED9 File Offset: 0x0000D0D9
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEmpty<TypeValuePair>(args);
			Assert.IsNotNull(context);
			Assert.That(typeof(TResult).DerivesFromOrEqual(context.MemberType));
			if (this._container.IsValidating)
			{
				this._container.Resolve(this.GetSubContext(context));
				yield return new List<object>
				{
					new ValidationMarker(typeof(TResult))
				};
			}
			else
			{
				yield return new List<object> { this._method((TObj)((object)this._container.Resolve(this.GetSubContext(context)))) };
			}
			yield break;
		}

		// Token: 0x040000EB RID: 235
		private readonly DiContainer _container;

		// Token: 0x040000EC RID: 236
		private readonly object _identifier;

		// Token: 0x040000ED RID: 237
		private readonly Func<TObj, TResult> _method;
	}
}
