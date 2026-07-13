using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000099 RID: 153
	public class MonoMemoryPool<TParam1, TParam2, TParam3, TParam4, TParam5, TValue> : MemoryPool<TParam1, TParam2, TParam3, TParam4, TParam5, TValue> where TValue : Component
	{
		// Token: 0x06000371 RID: 881 RVA: 0x0000970B File Offset: 0x0000790B
		protected override void OnCreated(TValue item)
		{
			item.gameObject.SetActive(false);
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000971E File Offset: 0x0000791E
		protected override void OnSpawned(TValue item)
		{
			item.gameObject.SetActive(true);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00009731 File Offset: 0x00007931
		protected override void OnDespawned(TValue item)
		{
			item.gameObject.SetActive(false);
		}
	}
}
