using System;
using UnityEngine;

namespace Vectrosity
{
	// Token: 0x0200048F RID: 1167
	public class CapInfo
	{
		// Token: 0x060018F5 RID: 6389 RVA: 0x00080A2C File Offset: 0x0007EC2C
		public CapInfo(EndCap capType, Texture texture, float ratio1, float ratio2, float offset1, float offset2, float scale1, float scale2, float[] uvHeights)
		{
			this.capType = capType;
			this.texture = texture;
			this.ratio1 = ratio1;
			this.ratio2 = ratio2;
			this.offset1 = offset1;
			this.offset2 = offset2;
			this.scale1 = scale1;
			this.scale2 = scale2;
			this.uvHeights = uvHeights;
		}

		// Token: 0x040015C1 RID: 5569
		public EndCap capType;

		// Token: 0x040015C2 RID: 5570
		public Texture texture;

		// Token: 0x040015C3 RID: 5571
		public float ratio1;

		// Token: 0x040015C4 RID: 5572
		public float ratio2;

		// Token: 0x040015C5 RID: 5573
		public float offset1;

		// Token: 0x040015C6 RID: 5574
		public float offset2;

		// Token: 0x040015C7 RID: 5575
		public float scale1;

		// Token: 0x040015C8 RID: 5576
		public float scale2;

		// Token: 0x040015C9 RID: 5577
		public float[] uvHeights;
	}
}
