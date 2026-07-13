using System;

namespace System.Text
{
	// Token: 0x02000289 RID: 649
	internal static class StringBuilderCache
	{
		// Token: 0x06001E14 RID: 7700 RVA: 0x000716DC File Offset: 0x0006F8DC
		public static StringBuilder Acquire(int capacity = 16)
		{
			if (capacity <= 360)
			{
				StringBuilder cachedInstance = StringBuilderCache.CachedInstance;
				if (cachedInstance != null && capacity <= cachedInstance.Capacity)
				{
					StringBuilderCache.CachedInstance = null;
					cachedInstance.Clear();
					return cachedInstance;
				}
			}
			return new StringBuilder(capacity);
		}

		// Token: 0x06001E15 RID: 7701 RVA: 0x00071718 File Offset: 0x0006F918
		public static void Release(StringBuilder sb)
		{
			if (sb.Capacity <= 360)
			{
				StringBuilderCache.CachedInstance = sb;
			}
		}

		// Token: 0x06001E16 RID: 7702 RVA: 0x0007172D File Offset: 0x0006F92D
		public static string GetStringAndRelease(StringBuilder sb)
		{
			string text = sb.ToString();
			StringBuilderCache.Release(sb);
			return text;
		}

		// Token: 0x0400106C RID: 4204
		private const int MAX_BUILDER_SIZE = 360;

		// Token: 0x0400106D RID: 4205
		[ThreadStatic]
		private static StringBuilder CachedInstance;
	}
}
