using System;

namespace Zenject
{
	// Token: 0x02000044 RID: 68
	public class FactoryToChoiceIdBinder<TParam1, TContract> : FactoryToChoiceBinder<TParam1, TContract>
	{
		// Token: 0x06000208 RID: 520 RVA: 0x0000605E File Offset: 0x0000425E
		public FactoryToChoiceIdBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00006068 File Offset: 0x00004268
		public FactoryToChoiceBinder<TParam1, TContract> WithId(object identifier)
		{
			base.BindInfo.Identifier = identifier;
			return this;
		}
	}
}
