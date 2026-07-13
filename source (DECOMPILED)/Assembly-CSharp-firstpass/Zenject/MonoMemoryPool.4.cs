using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000097 RID: 151
	public class MonoMemoryPool<TParam1, TParam2, TParam3, TValue> : MemoryPool<TParam1, TParam2, TParam3, TValue> where TValue : Component
	{
		// Token: 0x06000369 RID: 873 RVA: 0x00009689 File Offset: 0x00007889
		protected override void OnCreated(TValue item)
		{
			item.gameObject.SetActive(false);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0000969C File Offset: 0x0000789C
		protected override void OnSpawned(TValue item)
		{
			item.gameObject.SetActive(true);
		}

		// Token: 0x0600036B RID: 875 RVA: 0x000096AF File Offset: 0x000078AF
		protected override void OnDespawned(TValue item)
		{
			item.gameObject.SetActive(false);
		}
	}
}
