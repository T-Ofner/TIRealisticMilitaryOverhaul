using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000095 RID: 149
	public class MonoMemoryPool<TParam1, TValue> : MemoryPool<TParam1, TValue> where TValue : Component
	{
		// Token: 0x06000361 RID: 865 RVA: 0x00009607 File Offset: 0x00007807
		protected override void OnCreated(TValue item)
		{
			item.gameObject.SetActive(false);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000961A File Offset: 0x0000781A
		protected override void OnSpawned(TValue item)
		{
			item.gameObject.SetActive(true);
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000962D File Offset: 0x0000782D
		protected override void OnDespawned(TValue item)
		{
			item.gameObject.SetActive(false);
		}
	}
}
