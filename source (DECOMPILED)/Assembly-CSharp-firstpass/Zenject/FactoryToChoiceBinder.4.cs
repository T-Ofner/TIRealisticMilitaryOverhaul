using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000040 RID: 64
	public class FactoryToChoiceBinder<TParam1, TParam2, TParam3, TContract> : FactoryFromBinder<TParam1, TParam2, TParam3, TContract>
	{
		// Token: 0x060001FD RID: 509 RVA: 0x00005F10 File Offset: 0x00004110
		public FactoryToChoiceBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00005F1A File Offset: 0x0000411A
		public FactoryFromBinder<TParam1, TParam2, TParam3, TContract> ToSelf()
		{
			Assert.IsEqual(base.BindInfo.ToChoice, ToChoices.Self);
			return this;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00005F38 File Offset: 0x00004138
		public FactoryFromBinder<TParam1, TParam2, TParam3, TConcrete> To<TConcrete>() where TConcrete : TContract
		{
			base.BindInfo.ToChoice = ToChoices.Concrete;
			base.BindInfo.ToTypes = new List<Type> { typeof(TConcrete) };
			return new FactoryFromBinder<TParam1, TParam2, TParam3, TConcrete>(base.BindInfo, base.FactoryBindInfo);
		}
	}
}
