using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200066D RID: 1645
	internal sealed class OpHx : Op
	{
		// Token: 0x060022A6 RID: 8870 RVA: 0x000700B5 File Offset: 0x0006E2B5
		public OpHx(Register regLo, Register regHi)
		{
			this.regLo = regLo;
			this.regHi = regHi;
		}

		// Token: 0x060022A7 RID: 8871 RVA: 0x000700CC File Offset: 0x0006E2CC
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			if (!encoder.Verify(operand, OpKind.Register, instruction.GetOpKind(operand)))
			{
				return;
			}
			Register opRegister = instruction.GetOpRegister(operand);
			if (!encoder.Verify(operand, opRegister, this.regLo, this.regHi))
			{
				return;
			}
			encoder.EncoderFlags |= (EncoderFlags)(opRegister - this.regLo << 27);
		}

		// Token: 0x0400345B RID: 13403
		private readonly Register regLo;

		// Token: 0x0400345C RID: 13404
		private readonly Register regHi;
	}
}
