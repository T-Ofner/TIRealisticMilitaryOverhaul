using System;
using UnityEngine;
using UnityEngine.TextCore;

namespace TMPro
{
	// Token: 0x0200005F RID: 95
	[Serializable]
	public class TMP_TextElement
	{
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x000221E4 File Offset: 0x000203E4
		public TextElementType elementType
		{
			get
			{
				return this.m_ElementType;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x000221EC File Offset: 0x000203EC
		// (set) Token: 0x060004F0 RID: 1264 RVA: 0x000221F4 File Offset: 0x000203F4
		public uint unicode
		{
			get
			{
				return this.m_Unicode;
			}
			set
			{
				this.m_Unicode = value;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x000221FD File Offset: 0x000203FD
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x00022205 File Offset: 0x00020405
		public TMP_Asset textAsset
		{
			get
			{
				return this.m_TextAsset;
			}
			set
			{
				this.m_TextAsset = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0002220E File Offset: 0x0002040E
		// (set) Token: 0x060004F4 RID: 1268 RVA: 0x00022216 File Offset: 0x00020416
		public Glyph glyph
		{
			get
			{
				return this.m_Glyph;
			}
			set
			{
				this.m_Glyph = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0002221F File Offset: 0x0002041F
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x00022227 File Offset: 0x00020427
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

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x00022230 File Offset: 0x00020430
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x00022238 File Offset: 0x00020438
		public float scale
		{
			get
			{
				return this.m_Scale;
			}
			set
			{
				this.m_Scale = value;
			}
		}

		// Token: 0x04000488 RID: 1160
		[SerializeField]
		internal TextElementType m_ElementType;

		// Token: 0x04000489 RID: 1161
		[SerializeField]
		internal uint m_Unicode;

		// Token: 0x0400048A RID: 1162
		internal TMP_Asset m_TextAsset;

		// Token: 0x0400048B RID: 1163
		internal Glyph m_Glyph;

		// Token: 0x0400048C RID: 1164
		[SerializeField]
		internal uint m_GlyphIndex;

		// Token: 0x0400048D RID: 1165
		[SerializeField]
		internal float m_Scale;
	}
}
