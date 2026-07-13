using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200066F RID: 1647
	internal sealed class OpIsX : Op
	{
		// Token: 0x060022AA RID: 8874 RVA: 0x0007016F File Offset: 0x0006E36F
		public OpIsX(Register regLo, Register regHi)
		{
			this.regLo = regLo;
			this.regHi = regHi;
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x00070188 File Offset: 0x0006E388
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
			encoder.ImmSize = ImmSize.SizeIbReg;
			encoder.Immediate = (uint)((uint)(opRegister - this.regLo) << 4);
		}

		// Token: 0x0400345F RID: 13407
		private readonly Register regLo;

		// Token: 0x04003460 RID: 13408
		private readonly Register regHi;
	}
}
