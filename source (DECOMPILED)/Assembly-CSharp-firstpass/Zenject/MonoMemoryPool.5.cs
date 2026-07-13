using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000098 RID: 152
	public class MonoMemoryPool<TParam1, TParam2, TParam3, TParam4, TValue> : MemoryPool<TParam1, TParam2, TParam3, TParam4, TValue> where TValue : Component
	{
		// Token: 0x0600036D RID: 877 RVA: 0x000096CA File Offset: 0x000078CA
		protected override void OnCreated(TValue item)
		{
			item.gameObject.SetActive(false);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x000096DD File Offset: 0x000078DD
		protected override void OnSpawned(TValue item)
		{
			item.gameObject.SetActive(true);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x000096F0 File Offset: 0x000078F0
		protected override void OnDespawned(TValue item)
		{
			item.gameObject.SetActive(false);
		}
	}
}
