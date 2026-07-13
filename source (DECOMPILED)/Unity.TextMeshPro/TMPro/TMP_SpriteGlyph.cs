using System;
using UnityEngine;
using UnityEngine.TextCore;

namespace TMPro
{
	// Token: 0x0200004B RID: 75
	[Serializable]
	public class TMP_SpriteGlyph : Glyph
	{
		// Token: 0x0600034C RID: 844 RVA: 0x00013C4E File Offset: 0x00011E4E
		public TMP_SpriteGlyph()
		{
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00013C56 File Offset: 0x00011E56
		public TMP_SpriteGlyph(uint index, GlyphMetrics metrics, GlyphRect glyphRect, float scale, int atlasIndex)
		{
			base.index = index;
			base.metrics = metrics;
			base.glyphRect = glyphRect;
			base.scale = scale;
			base.atlasIndex = atlasIndex;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00013C83 File Offset: 0x00011E83
		public TMP_SpriteGlyph(uint index, GlyphMetrics metrics, GlyphRect glyphRect, float scale, int atlasIndex, Sprite sprite)
		{
			base.index = index;
			base.metrics = metrics;
			base.glyphRect = glyphRect;
			base.scale = scale;
			base.atlasIndex = atlasIndex;
			this.sprite = sprite;
		}

		// Token: 0x0400030B RID: 779
		public Sprite sprite;
	}
}
