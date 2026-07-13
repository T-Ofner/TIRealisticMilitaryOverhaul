using System;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200022C RID: 556
	[VisibleToOtherModules]
	internal class SystemClock
	{
		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x060017CA RID: 6090 RVA: 0x00026B0C File Offset: 0x00024D0C
		public static DateTime now
		{
			get
			{
				return DateTime.Now;
			}
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x00026B24 File Offset: 0x00024D24
		public static long ToUnixTimeMilliseconds(DateTime date)
		{
			return Convert.ToInt64((date.ToUniversalTime() - SystemClock.s_Epoch).TotalMilliseconds);
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x00026B54 File Offset: 0x00024D54
		public static long ToUnixTimeSeconds(DateTime date)
		{
			return Convert.ToInt64((date.ToUniversalTime() - SystemClock.s_Epoch).TotalSeconds);
		}

		// Token: 0x040007D5 RID: 2005
		private static readonly DateTime s_Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
	}
}
