using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200003D RID: 61
	public class FactoryToChoiceBinder<TContract> : FactoryFromBinder<TContract>
	{
		// Token: 0x060001F4 RID: 500 RVA: 0x00005DDB File Offset: 0x00003FDB
		public FactoryToChoiceBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00005DE5 File Offset: 0x00003FE5
		public FactoryFromBinder<TContract> ToSelf()
		{
			Assert.IsEqual(base.BindInfo.ToChoice, ToChoices.Self);
			return this;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00005E03 File Offset: 0x00004003
		public FactoryFromBinder<TConcrete> To<TConcrete>() where TConcrete : TContract
		{
			base.BindInfo.ToChoice = ToChoices.Concrete;
			base.BindInfo.ToTypes = new List<Type> { typeof(TConcrete) };
			return new FactoryFromBinder<TConcrete>(base.BindInfo, base.FactoryBindInfo);
		}
	}
}
