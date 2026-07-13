using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000071 RID: 113
	public class Compute_DT_EventArgs
	{
		// Token: 0x0600059E RID: 1438 RVA: 0x00026021 File Offset: 0x00024221
		public Compute_DT_EventArgs(Compute_DistanceTransform_EventTypes type, float progress)
		{
			this.EventType = type;
			this.ProgressPercentage = progress;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00026037 File Offset: 0x00024237
		public Compute_DT_EventArgs(Compute_DistanceTransform_EventTypes type, Color[] colors)
		{
			this.EventType = type;
			this.Colors = colors;
		}

		// Token: 0x040004FA RID: 1274
		public Compute_DistanceTransform_EventTypes EventType;

		// Token: 0x040004FB RID: 1275
		public float ProgressPercentage;

		// Token: 0x040004FC RID: 1276
		public Color[] Colors;
	}
}
