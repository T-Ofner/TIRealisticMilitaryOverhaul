using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000658 RID: 1624
	internal sealed class OpModRM_rm_reg_only : Op
	{
		// Token: 0x0600226F RID: 8815 RVA: 0x0006F802 File Offset: 0x0006DA02
		public OpModRM_rm_reg_only(Register regLo, Register regHi)
		{
			this.regLo = regLo;
			this.regHi = regHi;
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x0006F818 File Offset: 0x0006DA18
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			encoder.AddRegOrMem(in instruction, operand, this.regLo, this.regHi, false, true);
		}

		// Token: 0x0400344A RID: 13386
		private readonly Register regLo;

		// Token: 0x0400344B RID: 13387
		private readonly Register regHi;
	}
}
