using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000094 RID: 148
	public class MonoMemoryPool<TValue> : MemoryPool<TValue> where TValue : Component
	{
		// Token: 0x0600035D RID: 861 RVA: 0x000095C6 File Offset: 0x000077C6
		protected override void OnCreated(TValue item)
		{
			item.gameObject.SetActive(false);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x000095D9 File Offset: 0x000077D9
		protected override void OnSpawned(TValue item)
		{
			item.gameObject.SetActive(true);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x000095EC File Offset: 0x000077EC
		protected override void OnDespawned(TValue item)
		{
			item.gameObject.SetActive(false);
		}
	}
}
