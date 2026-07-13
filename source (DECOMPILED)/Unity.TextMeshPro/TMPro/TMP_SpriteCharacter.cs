using System;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200004A RID: 74
	[Serializable]
	public class TMP_SpriteCharacter : TMP_TextElement
	{
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00013B89 File Offset: 0x00011D89
		// (set) Token: 0x06000347 RID: 839 RVA: 0x00013B91 File Offset: 0x00011D91
		public string name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = value;
			}
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00013B9A File Offset: 0x00011D9A
		public TMP_SpriteCharacter()
		{
			this.m_ElementType = TextElementType.Sprite;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00013BA9 File Offset: 0x00011DA9
		public TMP_SpriteCharacter(uint unicode, TMP_SpriteGlyph glyph)
		{
			this.m_ElementType = TextElementType.Sprite;
			base.unicode = unicode;
			base.glyphIndex = glyph.index;
			base.glyph = glyph;
			base.scale = 1f;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00013BDD File Offset: 0x00011DDD
		public TMP_SpriteCharacter(uint unicode, TMP_SpriteAsset spriteAsset, TMP_SpriteGlyph glyph)
		{
			this.m_ElementType = TextElementType.Sprite;
			base.unicode = unicode;
			base.textAsset = spriteAsset;
			base.glyph = glyph;
			base.glyphIndex = glyph.index;
			base.scale = 1f;
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00013C18 File Offset: 0x00011E18
		internal TMP_SpriteCharacter(uint unicode, uint glyphIndex)
		{
			this.m_ElementType = TextElementType.Sprite;
			base.unicode = unicode;
			base.textAsset = null;
			base.glyph = null;
			base.glyphIndex = glyphIndex;
			base.scale = 1f;
		}

		// Token: 0x0400030A RID: 778
		[SerializeField]
		private string m_Name;
	}
}
