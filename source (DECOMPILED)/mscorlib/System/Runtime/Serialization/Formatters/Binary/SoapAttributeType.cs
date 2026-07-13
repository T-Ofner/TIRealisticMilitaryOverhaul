using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200072D RID: 1837
	[Serializable]
	internal enum SoapAttributeType
	{
		// Token: 0x0400287C RID: 10364
		None,
		// Token: 0x0400287D RID: 10365
		SchemaType,
		// Token: 0x0400287E RID: 10366
		Embedded,
		// Token: 0x0400287F RID: 10367
		XmlElement = 4,
		// Token: 0x04002880 RID: 10368
		XmlAttribute = 8
	}
}
