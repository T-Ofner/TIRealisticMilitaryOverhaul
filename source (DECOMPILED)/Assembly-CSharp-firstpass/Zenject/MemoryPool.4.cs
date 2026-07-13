using System;

namespace Zenject
{
	// Token: 0x0200008E RID: 142
	public class MemoryPool<TParam1, TParam2, TParam3, TValue> : MemoryPoolBase<TValue>, IMemoryPool<TParam1, TParam2, TParam3, TValue>, IMemoryPool
	{
		// Token: 0x06000342 RID: 834 RVA: 0x000091E4 File Offset: 0x000073E4
		public TValue Spawn(TParam1 param1, TParam2 param2, TParam3 param3)
		{
			TValue @internal = base.GetInternal();
			this.Reinitialize(param1, param2, param3, @internal);
			return @internal;
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00009203 File Offset: 0x00007403
		protected virtual void Reinitialize(TParam1 p1, TParam2 p2, TParam3 p3, TValue item)
		{
		}
	}
}
