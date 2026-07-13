using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000041 RID: 65
	public class FactoryToChoiceBinder<TParam1, TParam2, TParam3, TParam4, TContract> : FactoryFromBinder<TParam1, TParam2, TParam3, TParam4, TContract>
	{
		// Token: 0x06000200 RID: 512 RVA: 0x00005F77 File Offset: 0x00004177
		public FactoryToChoiceBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00005F81 File Offset: 0x00004181
		public FactoryFromBinder<TParam1, TParam2, TParam3, TParam4, TContract> ToSelf()
		{
			Assert.IsEqual(base.BindInfo.ToChoice, ToChoices.Self);
			return this;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00005F9F File Offset: 0x0000419F
		public FactoryFromBinder<TParam1, TParam2, TParam3, TParam4, TConcrete> To<TConcrete>() where TConcrete : TContract
		{
			base.BindInfo.ToChoice = ToChoices.Concrete;
			base.BindInfo.ToTypes = new List<Type> { typeof(TConcrete) };
			return new FactoryFromBinder<TParam1, TParam2, TParam3, TParam4, TConcrete>(base.BindInfo, base.FactoryBindInfo);
		}
	}
}
