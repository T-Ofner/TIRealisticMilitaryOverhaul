using System;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace TMPro
{
	// Token: 0x02000032 RID: 50
	[Serializable]
	public struct TMP_GlyphAdjustmentRecord
	{
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000979A File Offset: 0x0000799A
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x000097A2 File Offset: 0x000079A2
		public uint glyphIndex
		{
			get
			{
				return this.m_GlyphIndex;
			}
			set
			{
				this.m_GlyphIndex = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001AA RID: 426 RVA: 0x000097AB File Offset: 0x000079AB
		// (set) Token: 0x060001AB RID: 427 RVA: 0x000097B3 File Offset: 0x000079B3
		public TMP_GlyphValueRecord glyphValueRecord
		{
			get
			{
				return this.m_GlyphValueRecord;
			}
			set
			{
				this.m_GlyphValueRecord = value;
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000097BC File Offset: 0x000079BC
		public TMP_GlyphAdjustmentRecord(uint glyphIndex, TMP_GlyphValueRecord glyphValueRecord)
		{
			this.m_GlyphIndex = glyphIndex;
			this.m_GlyphValueRecord = glyphValueRecord;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x000097CC File Offset: 0x000079CC
		internal TMP_GlyphAdjustmentRecord(GlyphAdjustmentRecord adjustmentRecord)
		{
			this.m_GlyphIndex = adjustmentRecord.glyphIndex;
			this.m_GlyphValueRecord = new TMP_GlyphValueRecord(adjustmentRecord.glyphValueRecord);
		}

		// Token: 0x04000138 RID: 312
		[SerializeField]
		internal uint m_GlyphIndex;

		// Token: 0x04000139 RID: 313
		[SerializeField]
		internal TMP_GlyphValueRecord m_GlyphValueRecord;
	}
}
