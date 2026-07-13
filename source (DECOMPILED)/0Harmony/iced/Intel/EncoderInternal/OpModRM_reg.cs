using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000659 RID: 1625
	internal sealed class OpModRM_reg : Op
	{
		// Token: 0x06002271 RID: 8817 RVA: 0x0006F830 File Offset: 0x0006DA30
		public OpModRM_reg(Register regLo, Register regHi)
		{
			this.regLo = regLo;
			this.regHi = regHi;
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x0006F846 File Offset: 0x0006DA46
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			encoder.AddModRMRegister(in instruction, operand, this.regLo, this.regHi);
		}

		// Token: 0x0400344C RID: 13388
		private readonly Register regLo;

		// Token: 0x0400344D RID: 13389
		private readonly Register regHi;
	}
}
