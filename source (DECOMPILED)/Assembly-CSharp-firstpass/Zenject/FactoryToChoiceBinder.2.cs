using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200003E RID: 62
	public class FactoryToChoiceBinder<TParam1, TContract> : FactoryFromBinder<TParam1, TContract>
	{
		// Token: 0x060001F7 RID: 503 RVA: 0x00005E42 File Offset: 0x00004042
		public FactoryToChoiceBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00005E4C File Offset: 0x0000404C
		public FactoryFromBinder<TParam1, TContract> ToSelf()
		{
			Assert.IsEqual(base.BindInfo.ToChoice, ToChoices.Self);
			return this;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00005E6A File Offset: 0x0000406A
		public FactoryFromBinder<TParam1, TConcrete> To<TConcrete>() where TConcrete : TContract
		{
			base.BindInfo.ToChoice = ToChoices.Concrete;
			base.BindInfo.ToTypes = new List<Type> { typeof(TConcrete) };
			return new FactoryFromBinder<TParam1, TConcrete>(base.BindInfo, base.FactoryBindInfo);
		}
	}
}
