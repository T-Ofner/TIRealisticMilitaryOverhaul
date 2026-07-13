using System;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200064F RID: 1615
	[Flags]
	internal enum EncFlags2 : uint
	{
		// Token: 0x0400340A RID: 13322
		None = 0U,
		// Token: 0x0400340B RID: 13323
		OpCodeShift = 0U,
		// Token: 0x0400340C RID: 13324
		OpCodeIs2Bytes = 65536U,
		// Token: 0x0400340D RID: 13325
		TableShift = 17U,
		// Token: 0x0400340E RID: 13326
		TableMask = 7U,
		// Token: 0x0400340F RID: 13327
		MandatoryPrefixShift = 20U,
		// Token: 0x04003410 RID: 13328
		MandatoryPrefixMask = 3U,
		// Token: 0x04003411 RID: 13329
		WBitShift = 22U,
		// Token: 0x04003412 RID: 13330
		WBitMask = 3U,
		// Token: 0x04003413 RID: 13331
		LBitShift = 24U,
		// Token: 0x04003414 RID: 13332
		LBitMask = 7U,
		// Token: 0x04003415 RID: 13333
		GroupIndexShift = 27U,
		// Token: 0x04003416 RID: 13334
		GroupIndexMask = 7U,
		// Token: 0x04003417 RID: 13335
		HasMandatoryPrefix = 1073741824U,
		// Token: 0x04003418 RID: 13336
		HasGroupIndex = 2147483648U
	}
}
