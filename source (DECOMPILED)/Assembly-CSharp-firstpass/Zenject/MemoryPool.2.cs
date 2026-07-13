using System;

namespace Zenject
{
	// Token: 0x0200008C RID: 140
	public class MemoryPool<TParam1, TValue> : MemoryPoolBase<TValue>, IMemoryPool<TParam1, TValue>, IMemoryPool
	{
		// Token: 0x0600033C RID: 828 RVA: 0x00009194 File Offset: 0x00007394
		public TValue Spawn(TParam1 param)
		{
			TValue @internal = base.GetInternal();
			this.Reinitialize(param, @internal);
			return @internal;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x000091B1 File Offset: 0x000073B1
		protected virtual void Reinitialize(TParam1 p1, TValue item)
		{
		}
	}
}
