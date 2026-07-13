using System;
using System.ComponentModel;

namespace UnityEngine
{
	// Token: 0x02000010 RID: 16
	public struct JointLimits
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002304 File Offset: 0x00000504
		// (set) Token: 0x0600002C RID: 44 RVA: 0x0000231C File Offset: 0x0000051C
		public float min
		{
			get
			{
				return this.m_Min;
			}
			set
			{
				this.m_Min = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002328 File Offset: 0x00000528
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002340 File Offset: 0x00000540
		public float max
		{
			get
			{
				return this.m_Max;
			}
			set
			{
				this.m_Max = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600002F RID: 47 RVA: 0x0000234C File Offset: 0x0000054C
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00002364 File Offset: 0x00000564
		public float bounciness
		{
			get
			{
				return this.m_Bounciness;
			}
			set
			{
				this.m_Bounciness = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002370 File Offset: 0x00000570
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00002388 File Offset: 0x00000588
		public float bounceMinVelocity
		{
			get
			{
				return this.m_BounceMinVelocity;
			}
			set
			{
				this.m_BounceMinVelocity = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002394 File Offset: 0x00000594
		// (set) Token: 0x06000034 RID: 52 RVA: 0x000023AC File Offset: 0x000005AC
		public float contactDistance
		{
			get
			{
				return this.m_ContactDistance;
			}
			set
			{
				this.m_ContactDistance = value;
			}
		}

		// Token: 0x04000038 RID: 56
		private float m_Min;

		// Token: 0x04000039 RID: 57
		private float m_Max;

		// Token: 0x0400003A RID: 58
		private float m_Bounciness;

		// Token: 0x0400003B RID: 59
		private float m_BounceMinVelocity;

		// Token: 0x0400003C RID: 60
		private float m_ContactDistance;

		// Token: 0x0400003D RID: 61
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("minBounce and maxBounce are replaced by a single JointLimits.bounciness for both limit ends.", true)]
		public float minBounce;

		// Token: 0x0400003E RID: 62
		[Obsolete("minBounce and maxBounce are replaced by a single JointLimits.bounciness for both limit ends.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public float maxBounce;
	}
}
