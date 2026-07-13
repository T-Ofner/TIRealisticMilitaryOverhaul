using System;

namespace Zenject
{
	// Token: 0x02000048 RID: 72
	public class FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TContract> : FactoryToChoiceBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TContract>
	{
		// Token: 0x06000210 RID: 528 RVA: 0x000060C2 File Offset: 0x000042C2
		public FactoryToChoiceIdBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x06000211 RID: 529 RVA: 0x000060CC File Offset: 0x000042CC
		public FactoryToChoiceBinder<TParam1, TParam2, TParam3, TParam4, TParam5, TContract> WithId(object identifier)
		{
			base.BindInfo.Identifier = identifier;
			return this;
		}
	}
}
