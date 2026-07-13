using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001A3 RID: 419
	[UsedByNativeCode]
	public struct GradientColorKey
	{
		// Token: 0x06001225 RID: 4645 RVA: 0x0001A405 File Offset: 0x00018605
		public GradientColorKey(Color col, float time)
		{
			this.color = col;
			this.time = time;
		}

		// Token: 0x040006B7 RID: 1719
		public Color color;

		// Token: 0x040006B8 RID: 1720
		public float time;
	}
}
