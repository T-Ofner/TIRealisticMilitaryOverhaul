using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200065D RID: 1629
	internal sealed class OpRegSTi : Op
	{
		// Token: 0x06002279 RID: 8825 RVA: 0x0006F96C File Offset: 0x0006DB6C
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			if (!encoder.Verify(operand, OpKind.Register, instruction.GetOpKind(operand)))
			{
				return;
			}
			Register opRegister = instruction.GetOpRegister(operand);
			if (!encoder.Verify(operand, opRegister, Register.ST0, Register.ST7))
			{
				return;
			}
			encoder.OpCode |= (uint)(opRegister - Register.ST0);
		}
	}
}
