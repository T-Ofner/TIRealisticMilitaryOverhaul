using System;

namespace TMPro
{
	// Token: 0x020004F1 RID: 1265
	[Serializable]
	public class TMP_DigitValidator : TMP_InputValidator
	{
		// Token: 0x06001F5E RID: 8030 RVA: 0x000A29E7 File Offset: 0x000A0BE7
		public override char Validate(ref string text, ref int pos, char ch)
		{
			if (ch >= '0' && ch <= '9')
			{
				pos++;
				return ch;
			}
			return '\0';
		}
	}
}
