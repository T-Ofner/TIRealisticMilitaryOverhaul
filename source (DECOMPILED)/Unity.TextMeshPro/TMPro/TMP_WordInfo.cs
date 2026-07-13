using System;

namespace TMPro
{
	// Token: 0x02000078 RID: 120
	public struct TMP_WordInfo
	{
		// Token: 0x060005BC RID: 1468 RVA: 0x000267DC File Offset: 0x000249DC
		public string GetWord()
		{
			string text = string.Empty;
			TMP_CharacterInfo[] characterInfo = this.textComponent.textInfo.characterInfo;
			for (int i = this.firstCharacterIndex; i < this.lastCharacterIndex + 1; i++)
			{
				text += characterInfo[i].character.ToString();
			}
			return text;
		}

		// Token: 0x0400051D RID: 1309
		public TMP_Text textComponent;

		// Token: 0x0400051E RID: 1310
		public int firstCharacterIndex;

		// Token: 0x0400051F RID: 1311
		public int lastCharacterIndex;

		// Token: 0x04000520 RID: 1312
		public int characterCount;
	}
}
