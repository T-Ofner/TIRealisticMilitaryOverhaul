using System;

namespace Zenject
{
	// Token: 0x0200004C RID: 76
	public class MemoryPoolInitialSizeBinder<TContract> : MemoryPoolExpandBinder<TContract>
	{
		// Token: 0x0600021B RID: 539 RVA: 0x00006257 File Offset: 0x00004457
		public MemoryPoolInitialSizeBinder(BindInfo bindInfo, FactoryBindInfo factoryBindInfo, MemoryPoolBindInfo poolBindInfo)
			: base(bindInfo, factoryBindInfo, poolBindInfo)
		{
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00006262 File Offset: 0x00004462
		public MemoryPoolExpandBinder<TContract> WithInitialSize(int size)
		{
			base.MemoryPoolBindInfo.InitialSize = size;
			return this;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00006271 File Offset: 0x00004471
		public FactoryToChoiceIdBinder<TContract> WithFixedSize(int size)
		{
			base.MemoryPoolBindInfo.InitialSize = size;
			base.MemoryPoolBindInfo.ExpandMethod = PoolExpandMethods.Fixed;
			return this;
		}
	}
}
