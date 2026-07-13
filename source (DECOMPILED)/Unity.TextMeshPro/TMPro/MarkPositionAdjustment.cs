using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000008 RID: 8
	[Serializable]
	public struct MarkPositionAdjustment
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000233B File Offset: 0x0000053B
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00002343 File Offset: 0x00000543
		public float xPositionAdjustment
		{
			get
			{
				return this.m_XPositionAdjustment;
			}
			set
			{
				this.m_XPositionAdjustment = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000017 RID: 23 RVA: 0x0000234C File Offset: 0x0000054C
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002354 File Offset: 0x00000554
		public float yPositionAdjustment
		{
			get
			{
				return this.m_YPositionAdjustment;
			}
			set
			{
				this.m_YPositionAdjustment = value;
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000235D File Offset: 0x0000055D
		public MarkPositionAdjustment(float x, float y)
		{
			this.m_XPositionAdjustment = x;
			this.m_YPositionAdjustment = y;
		}

		// Token: 0x04000010 RID: 16
		[SerializeField]
		private float m_XPositionAdjustment;

		// Token: 0x04000011 RID: 17
		[SerializeField]
		private float m_YPositionAdjustment;
	}
}
