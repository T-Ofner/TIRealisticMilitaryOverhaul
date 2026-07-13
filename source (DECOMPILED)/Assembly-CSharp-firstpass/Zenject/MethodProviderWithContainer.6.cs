using System;
using System.Collections.Generic;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x020000F1 RID: 241
	public class MethodProviderWithContainer<TParam1, TParam2, TParam3, TParam4, TParam5, TValue> : IProvider
	{
		// Token: 0x060005CB RID: 1483 RVA: 0x0000F3C4 File Offset: 0x0000D5C4
		public MethodProviderWithContainer(global::ModestTree.Util.Func<DiContainer, TParam1, TParam2, TParam3, TParam4, TParam5, TValue> method)
		{
			this._method = method;
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0000F3D3 File Offset: 0x0000D5D3
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TValue);
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0000F3DF File Offset: 0x0000D5DF
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEqual(args.Count, 5);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
			Assert.That(args[0].Type.DerivesFromOrEqual(typeof(TParam1)));
			Assert.That(args[1].Type.DerivesFromOrEqual(typeof(TParam2)));
			Assert.That(args[2].Type.DerivesFromOrEqual(typeof(TParam3)));
			Assert.That(args[3].Type.DerivesFromOrEqual(typeof(TParam4)));
			Assert.That(args[4].Type.DerivesFromOrEqual(typeof(TParam5)));
			if (context.Container.IsValidating)
			{
				yield return new List<object>
				{
					new ValidationMarker(typeof(TValue))
				};
			}
			else
			{
				yield return new List<object> { this._method(context.Container, (TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value), (TParam3)((object)args[2].Value), (TParam4)((object)args[3].Value), (TParam5)((object)args[4].Value)) };
			}
			yield break;
		}

		// Token: 0x04000109 RID: 265
		private readonly global::ModestTree.Util.Func<DiContainer, TParam1, TParam2, TParam3, TParam4, TParam5, TValue> _method;
	}
}
