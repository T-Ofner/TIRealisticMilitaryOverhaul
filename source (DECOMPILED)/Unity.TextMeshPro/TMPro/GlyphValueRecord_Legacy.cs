using System;
using UnityEngine.TextCore.LowLevel;

namespace TMPro
{
	// Token: 0x0200002A RID: 42
	[Serializable]
	public struct GlyphValueRecord_Legacy
	{
		// Token: 0x0600016C RID: 364 RVA: 0x00008AB2 File Offset: 0x00006CB2
		internal GlyphValueRecord_Legacy(GlyphValueRecord valueRecord)
		{
			this.xPlacement = valueRecord.xPlacement;
			this.yPlacement = valueRecord.yPlacement;
			this.xAdvance = valueRecord.xAdvance;
			this.yAdvance = valueRecord.yAdvance;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00008AE8 File Offset: 0x00006CE8
		public static GlyphValueRecord_Legacy operator +(GlyphValueRecord_Legacy a, GlyphValueRecord_Legacy b)
		{
			GlyphValueRecord_Legacy glyphValueRecord_Legacy;
			glyphValueRecord_Legacy.xPlacement = a.xPlacement + b.xPlacement;
			glyphValueRecord_Legacy.yPlacement = a.yPlacement + b.yPlacement;
			glyphValueRecord_Legacy.xAdvance = a.xAdvance + b.xAdvance;
			glyphValueRecord_Legacy.yAdvance = a.yAdvance + b.yAdvance;
			return glyphValueRecord_Legacy;
		}

		// Token: 0x04000117 RID: 279
		public float xPlacement;

		// Token: 0x04000118 RID: 280
		public float yPlacement;

		// Token: 0x04000119 RID: 281
		public float xAdvance;

		// Token: 0x0400011A RID: 282
		public float yAdvance;
	}
}
