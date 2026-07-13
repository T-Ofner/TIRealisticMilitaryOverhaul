using System;

namespace TMPro
{
	// Token: 0x02000077 RID: 119
	public struct TMP_LinkInfo
	{
		// Token: 0x060005B8 RID: 1464 RVA: 0x00026704 File Offset: 0x00024904
		internal void SetLinkID(char[] text, int startIndex, int length)
		{
			if (this.linkID == null || this.linkID.Length < length)
			{
				this.linkID = new char[length];
			}
			for (int i = 0; i < length; i++)
			{
				this.linkID[i] = text[startIndex + i];
			}
			this.linkIdLength = length;
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00026750 File Offset: 0x00024950
		public string GetLinkText()
		{
			string text = string.Empty;
			TMP_TextInfo textInfo = this.textComponent.textInfo;
			for (int i = this.linkTextfirstCharacterIndex; i < this.linkTextfirstCharacterIndex + this.linkTextLength; i++)
			{
				text += textInfo.characterInfo[i].character.ToString();
			}
			return text;
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x000267AA File Offset: 0x000249AA
		public string GetLink()
		{
			return this.GetLinkID();
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x000267B2 File Offset: 0x000249B2
		public string GetLinkID()
		{
			if (this.textComponent == null)
			{
				return string.Empty;
			}
			return new string(this.linkID, 0, this.linkIdLength);
		}

		// Token: 0x04000516 RID: 1302
		public TMP_Text textComponent;

		// Token: 0x04000517 RID: 1303
		public int hashCode;

		// Token: 0x04000518 RID: 1304
		public int linkIdFirstCharacterIndex;

		// Token: 0x04000519 RID: 1305
		public int linkIdLength;

		// Token: 0x0400051A RID: 1306
		public int linkTextfirstCharacterIndex;

		// Token: 0x0400051B RID: 1307
		public int linkTextLength;

		// Token: 0x0400051C RID: 1308
		internal char[] linkID;
	}
}
