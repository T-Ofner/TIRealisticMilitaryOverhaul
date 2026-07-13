using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Zenject
{
	// Token: 0x02000071 RID: 113
	public class Factory<TParam1, TParam2, TParam3, TParam4, TValue> : PlaceholderFactory<TValue>, IFactory<TParam1, TParam2, TParam3, TParam4, TValue>, IFactory
	{
		// Token: 0x060002FA RID: 762 RVA: 0x00008B8F File Offset: 0x00006D8F
		[NotNull]
		public TValue Create(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4)
		{
			return base.CreateInternal(new List<TypeValuePair>
			{
				InjectUtil.CreateTypePair<TParam1>(param1),
				InjectUtil.CreateTypePair<TParam2>(param2),
				InjectUtil.CreateTypePair<TParam3>(param3),
				InjectUtil.CreateTypePair<TParam4>(param4)
			});
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060002FB RID: 763 RVA: 0x00008BCD File Offset: 0x00006DCD
		protected sealed override IEnumerable<Type> ParamTypes
		{
			get
			{
				yield return typeof(TParam1);
				yield return typeof(TParam2);
				yield return typeof(TParam3);
				yield return typeof(TParam4);
				yield break;
			}
		}
	}
}
