using System;
using System.Collections.Generic;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000042 RID: 66
	public class FactoryToChoiceBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TContract> : FactoryFromBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TContract>
	{
		// Token: 0x06000203 RID: 515 RVA: 0x00005FDE File Offset: 0x000041DE
		public FactoryToChoiceBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00005FE8 File Offset: 0x000041E8
		public FactoryFromBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TContract> ToSelf()
		{
			Assert.IsEqual(base.BindInfo.ToChoice, ToChoices.Self);
			return this;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00006006 File Offset: 0x00004206
		public FactoryFromBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TConcrete> To<TConcrete>() where TConcrete : TContract
		{
			base.BindInfo.ToChoice = ToChoices.Concrete;
			base.BindInfo.ToTypes = new List<Type> { typeof(TConcrete) };
			return new FactoryFromBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TConcrete>(base.BindInfo, base.FactoryBindInfo);
		}
	}
}
