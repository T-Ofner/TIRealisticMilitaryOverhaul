using System;

namespace System.Resources
{
	// Token: 0x020002AD RID: 685
	[Serializable]
	internal enum ResourceTypeCode
	{
		// Token: 0x04001102 RID: 4354
		Null,
		// Token: 0x04001103 RID: 4355
		String,
		// Token: 0x04001104 RID: 4356
		Boolean,
		// Token: 0x04001105 RID: 4357
		Char,
		// Token: 0x04001106 RID: 4358
		Byte,
		// Token: 0x04001107 RID: 4359
		SByte,
		// Token: 0x04001108 RID: 4360
		Int16,
		// Token: 0x04001109 RID: 4361
		UInt16,
		// Token: 0x0400110A RID: 4362
		Int32,
		// Token: 0x0400110B RID: 4363
		UInt32,
		// Token: 0x0400110C RID: 4364
		Int64,
		// Token: 0x0400110D RID: 4365
		UInt64,
		// Token: 0x0400110E RID: 4366
		Single,
		// Token: 0x0400110F RID: 4367
		Double,
		// Token: 0x04001110 RID: 4368
		Decimal,
		// Token: 0x04001111 RID: 4369
		DateTime,
		// Token: 0x04001112 RID: 4370
		TimeSpan,
		// Token: 0x04001113 RID: 4371
		LastPrimitive = 16,
		// Token: 0x04001114 RID: 4372
		ByteArray = 32,
		// Token: 0x04001115 RID: 4373
		Stream,
		// Token: 0x04001116 RID: 4374
		StartOfUserTypes = 64
	}
}
