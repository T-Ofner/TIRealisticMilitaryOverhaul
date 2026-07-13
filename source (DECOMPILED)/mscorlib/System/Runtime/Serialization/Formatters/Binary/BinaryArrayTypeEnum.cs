using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200071F RID: 1823
	[Serializable]
	internal enum BinaryArrayTypeEnum
	{
		// Token: 0x0400280D RID: 10253
		Single,
		// Token: 0x0400280E RID: 10254
		Jagged,
		// Token: 0x0400280F RID: 10255
		Rectangular,
		// Token: 0x04002810 RID: 10256
		SingleOffset,
		// Token: 0x04002811 RID: 10257
		JaggedOffset,
		// Token: 0x04002812 RID: 10258
		RectangularOffset
	}
}
