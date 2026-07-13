using System;
using System.Collections.Generic;
using ModestTree;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x020000F0 RID: 240
	public class MethodProviderWithContainer<TParam1, TParam2, TParam3, TParam4, TValue> : IProvider
	{
		// Token: 0x060005C8 RID: 1480 RVA: 0x0000F38C File Offset: 0x0000D58C
		public MethodProviderWithContainer(global::ModestTree.Util.Func<DiContainer, TParam1, TParam2, TParam3, TParam4, TValue> method)
		{
			this._method = method;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0000F39B File Offset: 0x0000D59B
		public Type GetInstanceType(InjectContext context)
		{
			return typeof(TValue);
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0000F3A7 File Offset: 0x0000D5A7
		public IEnumerator<List<object>> GetAllInstancesWithInjectSplit(InjectContext context, List<TypeValuePair> args)
		{
			Assert.IsEqual(args.Count, 4);
			Assert.IsNotNull(context);
			Assert.That(typeof(TValue).DerivesFromOrEqual(context.MemberType));
			Assert.That(args[0].Type.DerivesFromOrEqual(typeof(TParam1)));
			Assert.That(args[1].Type.DerivesFromOrEqual(typeof(TParam2)));
			Assert.That(args[2].Type.DerivesFromOrEqual(typeof(TParam3)));
			Assert.That(args[3].Type.DerivesFromOrEqual(typeof(TParam4)));
			if (context.Container.IsValidating)
			{
				yield return new List<object>
				{
					new ValidationMarker(typeof(TValue))
				};
			}
			else
			{
				yield return new List<object> { this._method(context.Container, (TParam1)((object)args[0].Value), (TParam2)((object)args[1].Value), (TParam3)((object)args[2].Value), (TParam4)((object)args[3].Value)) };
			}
			yield break;
		}

		// Token: 0x04000108 RID: 264
		private readonly global::ModestTree.Util.Func<DiContainer, TParam1, TParam2, TParam3, TParam4, TValue> _method;
	}
}
