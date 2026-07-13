using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200079E RID: 1950
	internal sealed class OpCodeHandler_VEX_VK_R_Ib : OpCodeHandlerModRM
	{
		// Token: 0x0600251E RID: 9502 RVA: 0x0007FFCB File Offset: 0x0007E1CB
		public OpCodeHandler_VEX_VK_R_Ib(Code code, Register gpr)
		{
			this.code = code;
			this.gpr = gpr;
		}

		// Token: 0x0600251F RID: 9503 RVA: 0x0007FFE4 File Offset: 0x0007E1E4
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (((decoder.state.vvvv_invalidCheck | decoder.state.zs.extraRegisterBase) & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)decoder.state.reg + Register.K0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + this.gpr;
			}
			else
			{
				decoder.SetInvalidInstruction();
			}
			instruction.Op2Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x04003820 RID: 14368
		private readonly Code code;

		// Token: 0x04003821 RID: 14369
		private readonly Register gpr;
	}
}
