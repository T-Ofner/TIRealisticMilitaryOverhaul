using System;

namespace Zenject
{
	// Token: 0x02000090 RID: 144
	public class MemoryPool<TParam1, TParam2, TParam3, TParam4, TParam5, TValue> : MemoryPoolBase<TValue>, IMemoryPool<TParam1, TParam2, TParam3, TParam4, TParam5, TValue>, IMemoryPool
	{
		// Token: 0x06000348 RID: 840 RVA: 0x0000923C File Offset: 0x0000743C
		public TValue Spawn(TParam1 param1, TParam2 param2, TParam3 param3, TParam4 param4, TParam5 param5)
		{
			TValue @internal = base.GetInternal();
			this.Reinitialize(param1, param2, param3, param4, param5, @internal);
			return @internal;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000925F File Offset: 0x0000745F
		protected virtual void Reinitialize(TParam1 p1, TParam2 p2, TParam3 p3, TParam4 p4, TParam5 p5, TValue item)
		{
		}
	}
}
