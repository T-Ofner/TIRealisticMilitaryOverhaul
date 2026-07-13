using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Zenject
{
	// Token: 0x02000070 RID: 112
	public class Factory<TParam1, TParam2, TParam3, TValue> : PlaceholderFactory<TValue>, IFactory<TParam1, TParam2, TParam3, TValue>, IFactory
	{
		// Token: 0x060002F7 RID: 759 RVA: 0x00008B4D File Offset: 0x00006D4D
		[NotNull]
		public TValue Create(TParam1 param1, TParam2 param2, TParam3 param3)
		{
			return base.CreateInternal(new List<TypeValuePair>
			{
				InjectUtil.CreateTypePair<TParam1>(param1),
				InjectUtil.CreateTypePair<TParam2>(param2),
				InjectUtil.CreateTypePair<TParam3>(param3)
			});
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x00008B7E File Offset: 0x00006D7E
		protected sealed override IEnumerable<Type> ParamTypes
		{
			get
			{
				yield return typeof(TParam1);
				yield return typeof(TParam2);
				yield return typeof(TParam3);
				yield break;
			}
		}
	}
}
