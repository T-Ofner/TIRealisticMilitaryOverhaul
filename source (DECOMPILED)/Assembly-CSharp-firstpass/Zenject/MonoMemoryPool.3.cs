using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000096 RID: 150
	public class MonoMemoryPool<TParam1, TParam2, TValue> : MemoryPool<TParam1, TParam2, TValue> where TValue : Component
	{
		// Token: 0x06000365 RID: 869 RVA: 0x00009648 File Offset: 0x00007848
		protected override void OnCreated(TValue item)
		{
			item.gameObject.SetActive(false);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0000965B File Offset: 0x0000785B
		protected override void OnSpawned(TValue item)
		{
			item.gameObject.SetActive(true);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0000966E File Offset: 0x0000786E
		protected override void OnDespawned(TValue item)
		{
			item.gameObject.SetActive(false);
		}
	}
}
