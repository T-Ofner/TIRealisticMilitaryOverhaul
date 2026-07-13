using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Zenject
{
	// Token: 0x02000072 RID: 114
	public class Factory<TParam1, TParam2, TParam3, TParam4, TParam5, TValue> : PlaceholderFactory<TValue>, IFactory<TParam1, TParam2, TParam3, TParam4, TParam5, TValue>, IFactory
	{
		// Token: 0x060002FD RID: 765 RVA: 0x00008BE0 File Offset: 0x00006DE0
		[NotNull]
		public TValue Create(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4, TParam5 param5)
		{
			return base.CreateInternal(new List<TypeValuePair>
			{
				InjectUtil.CreateTypePair<TParam1>(param1),
				InjectUtil.CreateTypePair<TParam2>(param2),
				InjectUtil.CreateTypePair<TParam3>(param3),
				InjectUtil.CreateTypePair<TParam4>(param4),
				InjectUtil.CreateTypePair<TParam5>(param5)
			});
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060002FE RID: 766 RVA: 0x00008C36 File Offset: 0x00006E36
		protected sealed override IEnumerable<Type> ParamTypes
		{
			get
			{
				yield return typeof(TParam1);
				yield return typeof(TParam2);
				yield return typeof(TParam3);
				yield return typeof(TParam4);
				yield return typeof(TParam5);
				yield break;
			}
		}
	}
}
