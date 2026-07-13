using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Iced.Intel
{
	// Token: 0x020005F9 RID: 1529
	[NullableContext(1)]
	[Nullable(0)]
	internal readonly struct BlockEncoderResult
	{
		// Token: 0x06001F77 RID: 8055 RVA: 0x00063F36 File Offset: 0x00062136
		[NullableContext(2)]
		internal BlockEncoderResult(ulong rip, List<RelocInfo> relocInfos, uint[] newInstructionOffsets, ConstantOffsets[] constantOffsets)
		{
			this.RIP = rip;
			this.RelocInfos = relocInfos;
			this.NewInstructionOffsets = newInstructionOffsets ?? Array2.Empty<uint>();
			this.ConstantOffsets = constantOffsets ?? Array2.Empty<ConstantOffsets>();
		}

		// Token: 0x040015B0 RID: 5552
		public readonly ulong RIP;

		// Token: 0x040015B1 RID: 5553
		[Nullable(2)]
		public readonly List<RelocInfo> RelocInfos;

		// Token: 0x040015B2 RID: 5554
		public readonly uint[] NewInstructionOffsets;

		// Token: 0x040015B3 RID: 5555
		public readonly ConstantOffsets[] ConstantOffsets;
	}
}
