using System;

namespace UnityEngine
{
	// Token: 0x020000EC RID: 236
	public struct CullingGroupEvent
	{
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0000794C File Offset: 0x00005B4C
		public int index
		{
			get
			{
				return this.m_Index;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x00007964 File Offset: 0x00005B64
		public bool isVisible
		{
			get
			{
				return (this.m_ThisState & 128) > 0;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00007988 File Offset: 0x00005B88
		public bool wasVisible
		{
			get
			{
				return (this.m_PrevState & 128) > 0;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x000079AC File Offset: 0x00005BAC
		public bool hasBecomeVisible
		{
			get
			{
				return this.isVisible && !this.wasVisible;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x000079D4 File Offset: 0x00005BD4
		public bool hasBecomeInvisible
		{
			get
			{
				return !this.isVisible && this.wasVisible;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x000079F8 File Offset: 0x00005BF8
		public int currentDistance
		{
			get
			{
				return (int)(this.m_ThisState & 127);
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x00007A14 File Offset: 0x00005C14
		public int previousDistance
		{
			get
			{
				return (int)(this.m_PrevState & 127);
			}
		}

		// Token: 0x0400030D RID: 781
		private int m_Index;

		// Token: 0x0400030E RID: 782
		private byte m_PrevState;

		// Token: 0x0400030F RID: 783
		private byte m_ThisState;

		// Token: 0x04000310 RID: 784
		private const byte kIsVisibleMask = 128;

		// Token: 0x04000311 RID: 785
		private const byte kDistanceMask = 127;
	}
}
