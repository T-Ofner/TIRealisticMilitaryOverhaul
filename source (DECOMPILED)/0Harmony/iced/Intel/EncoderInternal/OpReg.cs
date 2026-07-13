using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200065C RID: 1628
	internal sealed class OpReg : Op
	{
		// Token: 0x06002277 RID: 8823 RVA: 0x0006F933 File Offset: 0x0006DB33
		public OpReg(Register register)
		{
			this.register = register;
		}

		// Token: 0x06002278 RID: 8824 RVA: 0x0006F942 File Offset: 0x0006DB42
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			encoder.Verify(operand, OpKind.Register, instruction.GetOpKind(operand));
			encoder.Verify(operand, this.register, instruction.GetOpRegister(operand));
		}

		// Token: 0x04003452 RID: 13394
		private readonly Register register;
	}
}
