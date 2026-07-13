using System;
using System.Collections.Generic;

namespace TMPro
{
	// Token: 0x02000039 RID: 57
	internal static class TMP_ListPool<T>
	{
		// Token: 0x060002AB RID: 683 RVA: 0x0000F7E9 File Offset: 0x0000D9E9
		public static List<T> Get()
		{
			return TMP_ListPool<T>.s_ListPool.Get();
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000F7F5 File Offset: 0x0000D9F5
		public static void Release(List<T> toRelease)
		{
			TMP_ListPool<T>.s_ListPool.Release(toRelease);
		}

		// Token: 0x040001BC RID: 444
		private static readonly TMP_ObjectPool<List<T>> s_ListPool = new TMP_ObjectPool<List<T>>(null, delegate(List<T> l)
		{
			l.Clear();
		});
	}
}
