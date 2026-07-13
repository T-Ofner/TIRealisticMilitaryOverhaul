using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Security
{
	// Token: 0x02000553 RID: 1363
	[ComVisible(true)]
	[Serializable]
	public sealed class XmlSyntaxException : SystemException
	{
		// Token: 0x06003D5A RID: 15706 RVA: 0x000D9A84 File Offset: 0x000D7C84
		public XmlSyntaxException()
		{
		}

		// Token: 0x06003D5B RID: 15707 RVA: 0x000DCE2C File Offset: 0x000DB02C
		public XmlSyntaxException(int lineNumber)
			: base(string.Format(Locale.GetText("Invalid syntax on line {0}."), lineNumber))
		{
		}

		// Token: 0x06003D5C RID: 15708 RVA: 0x000DCE49 File Offset: 0x000DB049
		public XmlSyntaxException(int lineNumber, string message)
			: base(string.Format(Locale.GetText("Invalid syntax on line {0} - {1}."), lineNumber, message))
		{
		}

		// Token: 0x06003D5D RID: 15709 RVA: 0x000C8163 File Offset: 0x000C6363
		public XmlSyntaxException(string message)
			: base(message)
		{
		}

		// Token: 0x06003D5E RID: 15710 RVA: 0x000C816C File Offset: 0x000C636C
		public XmlSyntaxException(string message, Exception inner)
			: base(message, inner)
		{
		}

		// Token: 0x06003D5F RID: 15711 RVA: 0x00031FC1 File Offset: 0x000301C1
		internal XmlSyntaxException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
