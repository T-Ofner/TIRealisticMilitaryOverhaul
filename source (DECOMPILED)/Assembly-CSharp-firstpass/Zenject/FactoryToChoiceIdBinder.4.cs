using System;

namespace Zenject
{
	// Token: 0x02000046 RID: 70
	public class FactoryToChoiceIdBinder<TParam1, TParam2, TParam3, TContract> : FactoryToChoiceBinder<TParam1, TParam2, TParam3, TContract>
	{
		// Token: 0x0600020C RID: 524 RVA: 0x00006090 File Offset: 0x00004290
		public FactoryToChoiceIdBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000609A File Offset: 0x0000429A
		public FactoryToChoiceBinder<TParam1, TParam2, TParam3, TContract> WithId(object identifier)
		{
			base.BindInfo.Identifier = identifier;
			return this;
		}
	}
}
