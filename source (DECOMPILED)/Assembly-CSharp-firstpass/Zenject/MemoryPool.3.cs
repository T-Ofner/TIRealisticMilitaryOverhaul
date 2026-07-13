using System;

namespace Zenject
{
	// Token: 0x0200008D RID: 141
	public class MemoryPool<TParam1, TParam2, TValue> : MemoryPoolBase<TValue>, IMemoryPool<TParam1, TParam2, TValue>, IMemoryPool
	{
		// Token: 0x0600033F RID: 831 RVA: 0x000091BC File Offset: 0x000073BC
		public TValue Spawn(TParam1 param1, TParam2 param2)
		{
			TValue @internal = base.GetInternal();
			this.Reinitialize(param1, param2, @internal);
			return @internal;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x000091DA File Offset: 0x000073DA
		protected virtual void Reinitialize(TParam1 p1, TParam2 p2, TValue item)
		{
		}
	}
}
