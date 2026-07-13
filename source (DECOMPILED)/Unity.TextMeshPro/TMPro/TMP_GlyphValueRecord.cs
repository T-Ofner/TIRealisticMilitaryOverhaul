using System;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace TMPro
{
	// Token: 0x02000031 RID: 49
	[Serializable]
	public struct TMP_GlyphValueRecord
	{
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00009668 File Offset: 0x00007868
		// (set) Token: 0x0600019D RID: 413 RVA: 0x00009670 File Offset: 0x00007870
		public float xPlacement
		{
			get
			{
				return this.m_XPlacement;
			}
			set
			{
				this.m_XPlacement = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00009679 File Offset: 0x00007879
		// (set) Token: 0x0600019F RID: 415 RVA: 0x00009681 File Offset: 0x00007881
		public float yPlacement
		{
			get
			{
				return this.m_YPlacement;
			}
			set
			{
				this.m_YPlacement = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x0000968A File Offset: 0x0000788A
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x00009692 File Offset: 0x00007892
		public float xAdvance
		{
			get
			{
				return this.m_XAdvance;
			}
			set
			{
				this.m_XAdvance = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x0000969B File Offset: 0x0000789B
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x000096A3 File Offset: 0x000078A3
		public float yAdvance
		{
			get
			{
				return this.m_YAdvance;
			}
			set
			{
				this.m_YAdvance = value;
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x000096AC File Offset: 0x000078AC
		public TMP_GlyphValueRecord(float xPlacement, float yPlacement, float xAdvance, float yAdvance)
		{
			this.m_XPlacement = xPlacement;
			this.m_YPlacement = yPlacement;
			this.m_XAdvance = xAdvance;
			this.m_YAdvance = yAdvance;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x000096CB File Offset: 0x000078CB
		internal TMP_GlyphValueRecord(GlyphValueRecord_Legacy valueRecord)
		{
			this.m_XPlacement = valueRecord.xPlacement;
			this.m_YPlacement = valueRecord.yPlacement;
			this.m_XAdvance = valueRecord.xAdvance;
			this.m_YAdvance = valueRecord.yAdvance;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x000096FD File Offset: 0x000078FD
		internal TMP_GlyphValueRecord(GlyphValueRecord valueRecord)
		{
			this.m_XPlacement = valueRecord.xPlacement;
			this.m_YPlacement = valueRecord.yPlacement;
			this.m_XAdvance = valueRecord.xAdvance;
			this.m_YAdvance = valueRecord.yAdvance;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00009734 File Offset: 0x00007934
		public static TMP_GlyphValueRecord operator +(TMP_GlyphValueRecord a, TMP_GlyphValueRecord b)
		{
			TMP_GlyphValueRecord tmp_GlyphValueRecord;
			tmp_GlyphValueRecord.m_XPlacement = a.xPlacement + b.xPlacement;
			tmp_GlyphValueRecord.m_YPlacement = a.yPlacement + b.yPlacement;
			tmp_GlyphValueRecord.m_XAdvance = a.xAdvance + b.xAdvance;
			tmp_GlyphValueRecord.m_YAdvance = a.yAdvance + b.yAdvance;
			return tmp_GlyphValueRecord;
		}

		// Token: 0x04000134 RID: 308
		[SerializeField]
		internal float m_XPlacement;

		// Token: 0x04000135 RID: 309
		[SerializeField]
		internal float m_YPlacement;

		// Token: 0x04000136 RID: 310
		[SerializeField]
		internal float m_XAdvance;

		// Token: 0x04000137 RID: 311
		[SerializeField]
		internal float m_YAdvance;
	}
}
