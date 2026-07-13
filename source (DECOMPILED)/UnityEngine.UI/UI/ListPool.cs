using System;
using System.Collections.Generic;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	// Token: 0x0200003C RID: 60
	internal static class ListPool<T>
	{
		// Token: 0x06000487 RID: 1159 RVA: 0x00015A9F File Offset: 0x00013C9F
		private static void Clear(List<T> l)
		{
			l.Clear();
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00015AA7 File Offset: 0x00013CA7
		public static List<T> Get()
		{
			return ListPool<T>.s_ListPool.Get();
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00015AB3 File Offset: 0x00013CB3
		public static void Release(List<T> toRelease)
		{
			ListPool<T>.s_ListPool.Release(toRelease);
		}

		// Token: 0x0400017C RID: 380
		private static readonly ObjectPool<List<T>> s_ListPool = new ObjectPool<List<T>>(null, new UnityAction<List<T>>(ListPool<T>.Clear));
	}
}
