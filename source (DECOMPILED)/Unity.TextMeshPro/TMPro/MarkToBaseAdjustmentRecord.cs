using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	public struct MarkToBaseAdjustmentRecord
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0000236D File Offset: 0x0000056D
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002375 File Offset: 0x00000575
		public uint baseGlyphID
		{
			get
			{
				return this.m_BaseGlyphID;
			}
			set
			{
				this.m_BaseGlyphID = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001C RID: 28 RVA: 0x0000237E File Offset: 0x0000057E
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002386 File Offset: 0x00000586
		public GlyphAnchorPoint baseGlyphAnchorPoint
		{
			get
			{
				return this.m_BaseGlyphAnchorPoint;
			}
			set
			{
				this.m_BaseGlyphAnchorPoint = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001E RID: 30 RVA: 0x0000238F File Offset: 0x0000058F
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002397 File Offset: 0x00000597
		public uint markGlyphID
		{
			get
			{
				return this.m_MarkGlyphID;
			}
			set
			{
				this.m_MarkGlyphID = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000020 RID: 32 RVA: 0x000023A0 File Offset: 0x000005A0
		// (set) Token: 0x06000021 RID: 33 RVA: 0x000023A8 File Offset: 0x000005A8
		public MarkPositionAdjustment markPositionAdjustment
		{
			get
			{
				return this.m_MarkPositionAdjustment;
			}
			set
			{
				this.m_MarkPositionAdjustment = value;
			}
		}

		// Token: 0x04000012 RID: 18
		[SerializeField]
		private uint m_BaseGlyphID;

		// Token: 0x04000013 RID: 19
		[SerializeField]
		private GlyphAnchorPoint m_BaseGlyphAnchorPoint;

		// Token: 0x04000014 RID: 20
		[SerializeField]
		private uint m_MarkGlyphID;

		// Token: 0x04000015 RID: 21
		[SerializeField]
		private MarkPositionAdjustment m_MarkPositionAdjustment;
	}
}
