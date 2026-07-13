using System;

namespace Zenject
{
	// Token: 0x02000043 RID: 67
	public class FactoryToChoiceIdBinder<TContract> : FactoryToChoiceBinder<TContract>
	{
		// Token: 0x06000206 RID: 518 RVA: 0x00006045 File Offset: 0x00004245
		public FactoryToChoiceIdBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000604F File Offset: 0x0000424F
		public FactoryToChoiceBinder<TContract> WithId(object identifier)
		{
			base.BindInfo.Identifier = identifier;
			return this;
		}
	}
}
