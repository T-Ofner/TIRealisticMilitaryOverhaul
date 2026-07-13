using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000373 RID: 883
	[ComVisible(true)]
	[Serializable]
	public enum OperandType
	{
		// Token: 0x04001599 RID: 5529
		InlineBrTarget,
		// Token: 0x0400159A RID: 5530
		InlineField,
		// Token: 0x0400159B RID: 5531
		InlineI,
		// Token: 0x0400159C RID: 5532
		InlineI8,
		// Token: 0x0400159D RID: 5533
		InlineMethod,
		// Token: 0x0400159E RID: 5534
		InlineNone,
		// Token: 0x0400159F RID: 5535
		[Obsolete("This API has been deprecated.")]
		InlinePhi,
		// Token: 0x040015A0 RID: 5536
		InlineR,
		// Token: 0x040015A1 RID: 5537
		InlineSig = 9,
		// Token: 0x040015A2 RID: 5538
		InlineString,
		// Token: 0x040015A3 RID: 5539
		InlineSwitch,
		// Token: 0x040015A4 RID: 5540
		InlineTok,
		// Token: 0x040015A5 RID: 5541
		InlineType,
		// Token: 0x040015A6 RID: 5542
		InlineVar,
		// Token: 0x040015A7 RID: 5543
		ShortInlineBrTarget,
		// Token: 0x040015A8 RID: 5544
		ShortInlineI,
		// Token: 0x040015A9 RID: 5545
		ShortInlineR,
		// Token: 0x040015AA RID: 5546
		ShortInlineVar
	}
}
