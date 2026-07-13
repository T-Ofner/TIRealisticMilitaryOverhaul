using System;

namespace Iced.Intel
{
	// Token: 0x020005FA RID: 1530
	[Flags]
	internal enum BlockEncoderOptions
	{
		// Token: 0x040015B5 RID: 5557
		None = 0,
		// Token: 0x040015B6 RID: 5558
		DontFixBranches = 1,
		// Token: 0x040015B7 RID: 5559
		ReturnRelocInfos = 2,
		// Token: 0x040015B8 RID: 5560
		ReturnNewInstructionOffsets = 4,
		// Token: 0x040015B9 RID: 5561
		ReturnConstantOffsets = 8
	}
}
