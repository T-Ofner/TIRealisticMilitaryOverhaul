using System;

namespace Zenject
{
	// Token: 0x02000047 RID: 71
	public class FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TParam4, TContract> : FactoryToChoiceBinder<TParam1, TParam2, TParam3, TParam4, TContract>
	{
		// Token: 0x0600020E RID: 526 RVA: 0x000060A9 File Offset: 0x000042A9
		public FactoryToChoiceIdBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x0600020F RID: 527 RVA: 0x000060B3 File Offset: 0x000042B3
		public FactoryToChoiceBinder<TParam1, TParam2, TParam3, TParam4, TContract> WithId(object identifier)
		{
			base.BindInfo.Identifier = identifier;
			return this;
		}
	}
}
