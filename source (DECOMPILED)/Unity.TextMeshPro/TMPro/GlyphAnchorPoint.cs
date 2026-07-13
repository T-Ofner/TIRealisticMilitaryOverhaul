using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public struct GlyphAnchorPoint
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002319 File Offset: 0x00000519
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002321 File Offset: 0x00000521
		public float xCoordinate
		{
			get
			{
				return this.m_XCoordinate;
			}
			set
			{
				this.m_XCoordinate = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000013 RID: 19 RVA: 0x0000232A File Offset: 0x0000052A
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002332 File Offset: 0x00000532
		public float yCoordinate
		{
			get
			{
				return this.m_YCoordinate;
			}
			set
			{
				this.m_YCoordinate = value;
			}
		}

		// Token: 0x0400000E RID: 14
		[SerializeField]
		private float m_XCoordinate;

		// Token: 0x0400000F RID: 15
		[SerializeField]
		private float m_YCoordinate;
	}
}
