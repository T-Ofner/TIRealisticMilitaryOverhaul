using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Zenject
{
	// Token: 0x0200006F RID: 111
	public class Factory<TParam1, TParam2, TValue> : PlaceholderFactory<TValue>, IFactory<TParam1, TParam2, TValue>, IFactory
	{
		// Token: 0x060002F4 RID: 756 RVA: 0x00008B17 File Offset: 0x00006D17
		[NotNull]
		public TValue Create(TParam1 param1, TParam2 param2)
		{
			return base.CreateInternal(new List<TypeValuePair>
			{
				InjectUtil.CreateTypePair<TParam1>(param1),
				InjectUtil.CreateTypePair<TParam2>(param2)
			});
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00008B3C File Offset: 0x00006D3C
		protected sealed override IEnumerable<Type> ParamTypes
		{
			get
			{
				yield return typeof(TParam1);
				yield return typeof(TParam2);
				yield break;
			}
		}
	}
}
