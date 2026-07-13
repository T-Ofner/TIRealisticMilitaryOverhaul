using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001A4 RID: 420
	[UsedByNativeCode]
	public struct GradientAlphaKey
	{
		// Token: 0x06001226 RID: 4646 RVA: 0x0001A416 File Offset: 0x00018616
		public GradientAlphaKey(float alpha, float time)
		{
			this.alpha = alpha;
			this.time = time;
		}

		// Token: 0x040006B9 RID: 1721
		public float alpha;

		// Token: 0x040006BA RID: 1722
		public float time;
	}
}
