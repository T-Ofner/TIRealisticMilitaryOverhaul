using System;

namespace TMPro
{
	// Token: 0x02000034 RID: 52
	public struct GlyphPairKey
	{
		// Token: 0x060001B6 RID: 438 RVA: 0x00009870 File Offset: 0x00007A70
		public GlyphPairKey(uint firstGlyphIndex, uint secondGlyphIndex)
		{
			this.firstGlyphIndex = firstGlyphIndex;
			this.secondGlyphIndex = secondGlyphIndex;
			this.key = (secondGlyphIndex << 16) | firstGlyphIndex;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000988C File Offset: 0x00007A8C
		internal GlyphPairKey(TMP_GlyphPairAdjustmentRecord record)
		{
			this.firstGlyphIndex = record.firstAdjustmentRecord.glyphIndex;
			this.secondGlyphIndex = record.secondAdjustmentRecord.glyphIndex;
			this.key = (this.secondGlyphIndex << 16) | this.firstGlyphIndex;
		}

		// Token: 0x0400013D RID: 317
		public uint firstGlyphIndex;

		// Token: 0x0400013E RID: 318
		public uint secondGlyphIndex;

		// Token: 0x0400013F RID: 319
		public uint key;
	}
}
