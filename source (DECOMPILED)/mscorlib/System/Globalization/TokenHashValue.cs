using System;

namespace System.Globalization
{
	// Token: 0x02000405 RID: 1029
	internal class TokenHashValue
	{
		// Token: 0x06003116 RID: 12566 RVA: 0x000B06DA File Offset: 0x000AE8DA
		internal TokenHashValue(string tokenString, TokenType tokenType, int tokenValue)
		{
			this.tokenString = tokenString;
			this.tokenType = tokenType;
			this.tokenValue = tokenValue;
		}

		// Token: 0x040019AA RID: 6570
		internal string tokenString;

		// Token: 0x040019AB RID: 6571
		internal TokenType tokenType;

		// Token: 0x040019AC RID: 6572
		internal int tokenValue;
	}
}
