using System;

namespace Zenject
{
	// Token: 0x0200004B RID: 75
	public class MemoryPoolExpandBinder<TContract> : FactoryToChoiceIdBinder<TContract>
	{
		// Token: 0x06000216 RID: 534 RVA: 0x00006210 File Offset: 0x00004410
		public MemoryPoolExpandBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo, MemoryPoolBindInfo poolBindInfo)
			: base(bindInfo, factoryBindInfo)
		{
			this.MemoryPoolBindInfo = poolBindInfo;
			this.ExpandByOneAtATime();
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00006228 File Offset: 0x00004428
		// (set) Token: 0x06000218 RID: 536 RVA: 0x00006230 File Offset: 0x00004430
		private protected MemoryPoolBindInfo MemoryPoolBindInfo { protected get; private set; }

		// Token: 0x06000219 RID: 537 RVA: 0x00006239 File Offset: 0x00004439
		public FactoryToChoiceIdBinder<TContract> ExpandByOneAtATime()
		{
			this.MemoryPoolBindInfo.ExpandMethod = PoolExpandMethods.OneAtATime;
			return this;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00006248 File Offset: 0x00004448
		public FactoryToChoiceIdBinder<TContract> ExpandByDoubling()
		{
			this.MemoryPoolBindInfo.ExpandMethod = PoolExpandMethods.Double;
			return this;
		}
	}
}
