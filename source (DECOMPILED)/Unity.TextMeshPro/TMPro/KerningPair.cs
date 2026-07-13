using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace TMPro
{
	// Token: 0x0200002B RID: 43
	[Serializable]
	public class KerningPair
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00008B46 File Offset: 0x00006D46
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00008B4E File Offset: 0x00006D4E
		public uint firstGlyph
		{
			get
			{
				return this.m_FirstGlyph;
			}
			set
			{
				this.m_FirstGlyph = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00008B57 File Offset: 0x00006D57
		public GlyphValueRecord_Legacy firstGlyphAdjustments
		{
			get
			{
				return this.m_FirstGlyphAdjustments;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00008B5F File Offset: 0x00006D5F
		// (set) Token: 0x06000172 RID: 370 RVA: 0x00008B67 File Offset: 0x00006D67
		public uint secondGlyph
		{
			get
			{
				return this.m_SecondGlyph;
			}
			set
			{
				this.m_SecondGlyph = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00008B70 File Offset: 0x00006D70
		public GlyphValueRecord_Legacy secondGlyphAdjustments
		{
			get
			{
				return this.m_SecondGlyphAdjustments;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00008B78 File Offset: 0x00006D78
		public bool ignoreSpacingAdjustments
		{
			get
			{
				return this.m_IgnoreSpacingAdjustments;
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00008B80 File Offset: 0x00006D80
		public KerningPair()
		{
			this.m_FirstGlyph = 0U;
			this.m_FirstGlyphAdjustments = default(GlyphValueRecord_Legacy);
			this.m_SecondGlyph = 0U;
			this.m_SecondGlyphAdjustments = default(GlyphValueRecord_Legacy);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00008BAE File Offset: 0x00006DAE
		public KerningPair(uint left, uint right, float offset)
		{
			this.firstGlyph = left;
			this.m_SecondGlyph = right;
			this.xOffset = offset;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00008BCB File Offset: 0x00006DCB
		public KerningPair(uint firstGlyph, GlyphValueRecord_Legacy firstGlyphAdjustments, uint secondGlyph, GlyphValueRecord_Legacy secondGlyphAdjustments)
		{
			this.m_FirstGlyph = firstGlyph;
			this.m_FirstGlyphAdjustments = firstGlyphAdjustments;
			this.m_SecondGlyph = secondGlyph;
			this.m_SecondGlyphAdjustments = secondGlyphAdjustments;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00008BF0 File Offset: 0x00006DF0
		internal void ConvertLegacyKerningData()
		{
			this.m_FirstGlyphAdjustments.xAdvance = this.xOffset;
		}

		// Token: 0x0400011B RID: 283
		[FormerlySerializedAs("AscII_Left")]
		[SerializeField]
		private uint m_FirstGlyph;

		// Token: 0x0400011C RID: 284
		[SerializeField]
		private GlyphValueRecord_Legacy m_FirstGlyphAdjustments;

		// Token: 0x0400011D RID: 285
		[FormerlySerializedAs("AscII_Right")]
		[SerializeField]
		private uint m_SecondGlyph;

		// Token: 0x0400011E RID: 286
		[SerializeField]
		private GlyphValueRecord_Legacy m_SecondGlyphAdjustments;

		// Token: 0x0400011F RID: 287
		[FormerlySerializedAs("XadvanceOffset")]
		public float xOffset;

		// Token: 0x04000120 RID: 288
		internal static KerningPair empty = new KerningPair(0U, default(GlyphValueRecord_Legacy), 0U, default(GlyphValueRecord_Legacy));

		// Token: 0x04000121 RID: 289
		[SerializeField]
		private bool m_IgnoreSpacingAdjustments;
	}
}
