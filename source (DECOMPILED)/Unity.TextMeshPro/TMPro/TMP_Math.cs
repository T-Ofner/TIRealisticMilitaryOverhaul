using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000073 RID: 115
	public static class TMP_Math
	{
		// Token: 0x060005B3 RID: 1459 RVA: 0x00026666 File Offset: 0x00024866
		public static bool Approximately(float a, float b)
		{
			return b - 0.0001f < a && a < b + 0.0001f;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00026680 File Offset: 0x00024880
		public static int Mod(int a, int b)
		{
			int num = a % b;
			if (num >= 0)
			{
				return num;
			}
			return num + b;
		}

		// Token: 0x040004FD RID: 1277
		public const float FLOAT_MAX = 32767f;

		// Token: 0x040004FE RID: 1278
		public const float FLOAT_MIN = -32767f;

		// Token: 0x040004FF RID: 1279
		public const int INT_MAX = 2147483647;

		// Token: 0x04000500 RID: 1280
		public const int INT_MIN = -2147483647;

		// Token: 0x04000501 RID: 1281
		public const float FLOAT_UNSET = -32767f;

		// Token: 0x04000502 RID: 1282
		public const int INT_UNSET = -32767;

		// Token: 0x04000503 RID: 1283
		public static Vector2 MAX_16BIT = new Vector2(32767f, 32767f);

		// Token: 0x04000504 RID: 1284
		public static Vector2 MIN_16BIT = new Vector2(-32767f, -32767f);
	}
}
