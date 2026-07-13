using System;

namespace Zenject
{
	// Token: 0x0200008B RID: 139
	public class MemoryPool<TValue> : MemoryPoolBase<TValue>, IMemoryPool<TValue>, IMemoryPool
	{
		// Token: 0x06000339 RID: 825 RVA: 0x0000916C File Offset: 0x0000736C
		public TValue Spawn()
		{
			TValue @internal = base.GetInternal();
			this.Reinitialize(@internal);
			return @internal;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00009188 File Offset: 0x00007388
		protected virtual void Reinitialize(TValue item)
		{
		}
	}
}
