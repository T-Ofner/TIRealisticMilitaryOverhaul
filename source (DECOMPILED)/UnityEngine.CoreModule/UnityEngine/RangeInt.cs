using System;

namespace UnityEngine
{
	// Token: 0x020001EE RID: 494
	public struct RangeInt
	{
		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x060015AA RID: 5546 RVA: 0x00022D88 File Offset: 0x00020F88
		public int end
		{
			get
			{
				return this.start + this.length;
			}
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x00022DA7 File Offset: 0x00020FA7
		public RangeInt(int start, int length)
		{
			this.start = start;
			this.length = length;
		}

		// Token: 0x0400075B RID: 1883
		public int start;

		// Token: 0x0400075C RID: 1884
		public int length;
	}
}
