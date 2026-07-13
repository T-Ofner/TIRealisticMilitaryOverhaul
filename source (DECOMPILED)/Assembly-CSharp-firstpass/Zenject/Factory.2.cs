using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Zenject
{
	// Token: 0x0200006E RID: 110
	public class Factory<TParam1, TValue> : PlaceholderFactory<TValue>, IFactory<TParam1, TValue>, IFactory
	{
		// Token: 0x060002F1 RID: 753 RVA: 0x00008AED File Offset: 0x00006CED
		[NotNull]
		public TValue Create(TParam1 param)
		{
			return base.CreateInternal(new List<TypeValuePair> { InjectUtil.CreateTypePair<TParam1>(param) });
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x00008B06 File Offset: 0x00006D06
		protected sealed override IEnumerable<Type> ParamTypes
		{
			get
			{
				yield return typeof(TParam1);
				yield break;
			}
		}
	}
}
