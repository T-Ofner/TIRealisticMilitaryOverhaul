using System;

namespace Zenject
{
	// Token: 0x02000045 RID: 69
	public class FactoryToChoiceIdBinder<TParam1, TParam2, TContract> : FactoryToChoiceBinder<TParam1, TParam2, TContract>
	{
		// Token: 0x0600020A RID: 522 RVA: 0x00006077 File Offset: 0x00004277
		public FactoryToChoiceIdBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00006081 File Offset: 0x00004281
		public FactoryToChoiceBinder<TParam1, TParam2, TContract> WithId(object identifier)
		{
			base.BindInfo.Identifier = identifier;
			return this;
		}
	}
}
