using System;

namespace TMPro
{
	// Token: 0x02000064 RID: 100
	internal struct CharacterElement
	{
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x00023433 File Offset: 0x00021633
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x0002343B File Offset: 0x0002163B
		public uint Unicode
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

		// Token: 0x0600051D RID: 1309 RVA: 0x00023444 File Offset: 0x00021644
		public CharacterElement(TMP_TextElement textElement)
		{
			this.m_Unicode = textElement.unicode;
			this.m_TextElement = textElement;
		}

		// Token: 0x040004B0 RID: 1200
		private uint m_Unicode;

		// Token: 0x040004B1 RID: 1201
		private TMP_TextElement m_TextElement;
	}
}
