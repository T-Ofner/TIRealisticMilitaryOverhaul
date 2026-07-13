using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200003F RID: 63
	public class FactoryToChoiceBinder<TParam1, TParam2, TContract> : FactoryFromBinder<TParam1, TParam2, TContract>
	{
		// Token: 0x060001FA RID: 506 RVA: 0x00005EA9 File Offset: 0x000040A9
		public FactoryToChoiceBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00005EB3 File Offset: 0x000040B3
		public FactoryFromBinder<TParam1, TParam2, TContract> ToSelf()
		{
			Assert.IsEqual(base.BindInfo.ToChoice, ToChoices.Self);
			return this;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00005ED1 File Offset: 0x000040D1
		public FactoryFromBinder<TParam1, TParam2, TConcrete> To<TConcrete>() where TConcrete : TContract
		{
			base.BindInfo.ToChoice = ToChoices.Concrete;
			base.BindInfo.ToTypes = new List<Type> { typeof(TConcrete) };
			return new FactoryFromBinder<TParam1, TParam2, TConcrete>(base.BindInfo, base.FactoryBindInfo);
		}
	}
}
