using System;
using UnityEngine.TextCore;

namespace TMPro
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class TMP_Character : TMP_TextElement
	{
		// Token: 0x0600005B RID: 91 RVA: 0x00002982 File Offset: 0x00000B82
		public TMP_Character()
		{
			this.m_ElementType = TextElementType.Character;
			base.scale = 1f;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000299C File Offset: 0x00000B9C
		public TMP_Character(uint unicode, Glyph glyph)
		{
			this.m_ElementType = TextElementType.Character;
			base.unicode = unicode;
			base.textAsset = null;
			base.glyph = glyph;
			base.glyphIndex = glyph.index;
			base.scale = 1f;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000029D7 File Offset: 0x00000BD7
		public TMP_Character(uint unicode, TMP_FontAsset fontAsset, Glyph glyph)
		{
			this.m_ElementType = TextElementType.Character;
			base.unicode = unicode;
			base.textAsset = fontAsset;
			base.glyph = glyph;
			base.glyphIndex = glyph.index;
			base.scale = 1f;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002A12 File Offset: 0x00000C12
		internal TMP_Character(uint unicode, uint glyphIndex)
		{
			this.m_ElementType = TextElementType.Character;
			base.unicode = unicode;
			base.textAsset = null;
			base.glyph = null;
			base.glyphIndex = glyphIndex;
			base.scale = 1f;
		}
	}
}
