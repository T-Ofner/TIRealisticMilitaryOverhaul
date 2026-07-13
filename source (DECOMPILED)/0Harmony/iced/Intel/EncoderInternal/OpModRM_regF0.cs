using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200065B RID: 1627
	internal sealed class OpModRM_regF0 : Op
	{
		// Token: 0x06002275 RID: 8821 RVA: 0x0006F89A File Offset: 0x0006DA9A
		public OpModRM_regF0(Register regLo, Register regHi)
		{
			this.regLo = regLo;
			this.regHi = regHi;
		}

		// Token: 0x06002276 RID: 8822 RVA: 0x0006F8B0 File Offset: 0x0006DAB0
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			if (encoder.Bitness != 64 && instruction.GetOpKind(operand) == OpKind.Register && instruction.GetOpRegister(operand) >= this.regLo + 8 && instruction.GetOpRegister(operand) <= this.regLo + 15)
			{
				encoder.EncoderFlags |= EncoderFlags.PF0;
				encoder.AddModRMRegister(in instruction, operand, this.regLo + 8, this.regLo + 15);
				return;
			}
			encoder.AddModRMRegister(in instruction, operand, this.regLo, this.regHi);
		}

		// Token: 0x04003450 RID: 13392
		private readonly Register regLo;

		// Token: 0x04003451 RID: 13393
		private readonly Register regHi;
	}
}
