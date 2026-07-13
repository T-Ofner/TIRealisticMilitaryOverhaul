using System;

namespace Zenject
{
	// Token: 0x0200008F RID: 143
	public class MemoryPool<TParam1, TParam2, TParam3, TParam4, TValue> : MemoryPoolBase<TValue>, IMemoryPool<TParam1, TParam2, TParam3, TParam4, TValue>, IMemoryPool
	{
		// Token: 0x06000345 RID: 837 RVA: 0x00009210 File Offset: 0x00007410
		public TValue Spawn(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4)
		{
			TValue @internal = base.GetInternal();
			this.Reinitialize(param1, param2, param3, param4, @internal);
			return @internal;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00009231 File Offset: 0x00007431
		protected virtual void Reinitialize(TParam1 p1, TParam2 p2, TParam3 p3, TParam4 p4, TValue item)
		{
		}
	}
}
