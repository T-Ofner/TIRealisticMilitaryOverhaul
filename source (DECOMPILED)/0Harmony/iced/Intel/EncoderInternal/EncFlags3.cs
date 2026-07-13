using System;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000650 RID: 1616
	[Flags]
	internal enum EncFlags3 : uint
	{
		// Token: 0x0400341A RID: 13338
		None = 0U,
		// Token: 0x0400341B RID: 13339
		EncodingShift = 0U,
		// Token: 0x0400341C RID: 13340
		EncodingMask = 7U,
		// Token: 0x0400341D RID: 13341
		OperandSizeShift = 3U,
		// Token: 0x0400341E RID: 13342
		OperandSizeMask = 3U,
		// Token: 0x0400341F RID: 13343
		AddressSizeShift = 5U,
		// Token: 0x04003420 RID: 13344
		AddressSizeMask = 3U,
		// Token: 0x04003421 RID: 13345
		TupleTypeShift = 7U,
		// Token: 0x04003422 RID: 13346
		TupleTypeMask = 31U,
		// Token: 0x04003423 RID: 13347
		DefaultOpSize64 = 4096U,
		// Token: 0x04003424 RID: 13348
		HasRmGroupIndex = 8192U,
		// Token: 0x04003425 RID: 13349
		IntelForceOpSize64 = 16384U,
		// Token: 0x04003426 RID: 13350
		Fwait = 32768U,
		// Token: 0x04003427 RID: 13351
		Bit16or32 = 65536U,
		// Token: 0x04003428 RID: 13352
		Bit64 = 131072U,
		// Token: 0x04003429 RID: 13353
		Lock = 262144U,
		// Token: 0x0400342A RID: 13354
		Xacquire = 524288U,
		// Token: 0x0400342B RID: 13355
		Xrelease = 1048576U,
		// Token: 0x0400342C RID: 13356
		Rep = 2097152U,
		// Token: 0x0400342D RID: 13357
		Repne = 4194304U,
		// Token: 0x0400342E RID: 13358
		Bnd = 8388608U,
		// Token: 0x0400342F RID: 13359
		HintTaken = 16777216U,
		// Token: 0x04003430 RID: 13360
		Notrack = 33554432U,
		// Token: 0x04003431 RID: 13361
		Broadcast = 67108864U,
		// Token: 0x04003432 RID: 13362
		RoundingControl = 134217728U,
		// Token: 0x04003433 RID: 13363
		SuppressAllExceptions = 268435456U,
		// Token: 0x04003434 RID: 13364
		OpMaskRegister = 536870912U,
		// Token: 0x04003435 RID: 13365
		ZeroingMasking = 1073741824U,
		// Token: 0x04003436 RID: 13366
		RequireOpMaskRegister = 2147483648U
	}
}
