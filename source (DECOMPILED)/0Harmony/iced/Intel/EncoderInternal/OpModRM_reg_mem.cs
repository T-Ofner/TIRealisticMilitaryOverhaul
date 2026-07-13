using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200065A RID: 1626
	internal sealed class OpModRM_reg_mem : Op
	{
		// Token: 0x06002273 RID: 8819 RVA: 0x0006F85C File Offset: 0x0006DA5C
		public OpModRM_reg_mem(Register regLo, Register regHi)
		{
			this.regLo = regLo;
			this.regHi = regHi;
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x0006F872 File Offset: 0x0006DA72
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			encoder.AddModRMRegister(in instruction, operand, this.regLo, this.regHi);
			encoder.EncoderFlags |= EncoderFlags.RegIsMemory;
		}

		// Token: 0x0400344E RID: 13390
		private readonly Register regLo;

		// Token: 0x0400344F RID: 13391
		private readonly Register regHi;
	}
}
