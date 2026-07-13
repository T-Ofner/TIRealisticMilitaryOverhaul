using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200070C RID: 1804
	internal sealed class OpCodeHandler_SimpleReg : OpCodeHandler
	{
		// Token: 0x060023EC RID: 9196 RVA: 0x0007983F File Offset: 0x00077A3F
		public OpCodeHandler_SimpleReg(Code code, int index)
		{
			this.code = code;
			this.index = index;
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x00079858 File Offset: 0x00077A58
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			int operandSize = (int)decoder.state.operandSize;
			instruction.InternalSetCodeNoCheck(operandSize + this.code);
			instruction.Op0Register = operandSize * 16 + this.index + (int)decoder.state.zs.extraBaseRegisterBase + Register.AX;
		}

		// Token: 0x04003715 RID: 14101
		private readonly Code code;

		// Token: 0x04003716 RID: 14102
		private readonly int index;
	}
}
