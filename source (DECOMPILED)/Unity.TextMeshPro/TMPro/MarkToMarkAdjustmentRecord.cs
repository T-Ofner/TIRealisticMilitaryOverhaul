using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public struct MarkToMarkAdjustmentRecord
	{
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000023B1 File Offset: 0x000005B1
		// (set) Token: 0x06000023 RID: 35 RVA: 0x000023B9 File Offset: 0x000005B9
		public uint baseMarkGlyphID
		{
			get
			{
				return this.m_BaseMarkGlyphID;
			}
			set
			{
				this.m_BaseMarkGlyphID = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000023C2 File Offset: 0x000005C2
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000023CA File Offset: 0x000005CA
		public GlyphAnchorPoint baseMarkGlyphAnchorPoint
		{
			get
			{
				return this.m_BaseMarkGlyphAnchorPoint;
			}
			set
			{
				this.m_BaseMarkGlyphAnchorPoint = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000023D3 File Offset: 0x000005D3
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000023DB File Offset: 0x000005DB
		public uint combiningMarkGlyphID
		{
			get
			{
				return this.m_CombiningMarkGlyphID;
			}
			set
			{
				this.m_CombiningMarkGlyphID = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000023E4 File Offset: 0x000005E4
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000023EC File Offset: 0x000005EC
		public MarkPositionAdjustment combiningMarkPositionAdjustment
		{
			get
			{
				return this.m_CombiningMarkPositionAdjustment;
			}
			set
			{
				this.m_CombiningMarkPositionAdjustment = value;
			}
		}

		// Token: 0x04000016 RID: 22
		[SerializeField]
		private uint m_BaseMarkGlyphID;

		// Token: 0x04000017 RID: 23
		[SerializeField]
		private GlyphAnchorPoint m_BaseMarkGlyphAnchorPoint;

		// Token: 0x04000018 RID: 24
		[SerializeField]
		private uint m_CombiningMarkGlyphID;

		// Token: 0x04000019 RID: 25
		[SerializeField]
		private MarkPositionAdjustment m_CombiningMarkPositionAdjustment;
	}
}
