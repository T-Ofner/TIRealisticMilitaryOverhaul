using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200071E RID: 1822
	[Serializable]
	internal enum BinaryTypeEnum
	{
		// Token: 0x04002804 RID: 10244
		Primitive,
		// Token: 0x04002805 RID: 10245
		String,
		// Token: 0x04002806 RID: 10246
		Object,
		// Token: 0x04002807 RID: 10247
		ObjectUrt,
		// Token: 0x04002808 RID: 10248
		ObjectUser,
		// Token: 0x04002809 RID: 10249
		ObjectArray,
		// Token: 0x0400280A RID: 10250
		StringArray,
		// Token: 0x0400280B RID: 10251
		PrimitiveArray
	}
}
