using System;
using UnityEngine;

namespace Pixelplacement
{
	// Token: 0x02000517 RID: 1303
	public class LayerMaskHelper
	{
		// Token: 0x0600201D RID: 8221 RVA: 0x000A724F File Offset: 0x000A544F
		public static int OnlyIncluding(params int[] layers)
		{
			return LayerMaskHelper.MakeMask(layers);
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x000A7257 File Offset: 0x000A5457
		public static int Everything()
		{
			return -1;
		}

		// Token: 0x0600201F RID: 8223 RVA: 0x000A725A File Offset: 0x000A545A
		public static int Default()
		{
			return 1;
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x000A725D File Offset: 0x000A545D
		public static int Nothing()
		{
			return 0;
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x000A7260 File Offset: 0x000A5460
		public static int EverythingBut(params int[] layers)
		{
			return ~LayerMaskHelper.MakeMask(layers);
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x000A7269 File Offset: 0x000A5469
		public static bool ContainsLayer(LayerMask layerMask, int layer)
		{
			return (layerMask.value & (1 << layer)) != 0;
		}

		// Token: 0x06002023 RID: 8227 RVA: 0x000A727C File Offset: 0x000A547C
		private static int MakeMask(params int[] layers)
		{
			int num = 0;
			foreach (int num2 in layers)
			{
				num |= 1 << num2;
			}
			return num;
		}
	}
}
