using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Zenject
{
	// Token: 0x0200006D RID: 109
	public class Factory<TValue> : PlaceholderFactory<TValue>, IFactory<TValue>, IFactory
	{
		// Token: 0x060002EE RID: 750 RVA: 0x00008ACF File Offset: 0x00006CCF
		[NotNull]
		public TValue Create()
		{
			return base.CreateInternal(new List<TypeValuePair>());
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00008ADC File Offset: 0x00006CDC
		protected sealed override IEnumerable<Type> ParamTypes
		{
			get
			{
				yield break;
			}
		}
	}
}
