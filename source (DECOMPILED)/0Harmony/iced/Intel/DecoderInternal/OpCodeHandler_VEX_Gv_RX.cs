using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200078E RID: 1934
	internal sealed class OpCodeHandler_VEX_Gv_RX : OpCodeHandlerModRM
	{
		// Token: 0x060024FE RID: 9470 RVA: 0x0007F2B8 File Offset: 0x0007D4B8
		public OpCodeHandler_VEX_Gv_RX(Register baseReg, Code code32, Code code64)
		{
			this.baseReg = baseReg;
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x060024FF RID: 9471 RVA: 0x0007F2D8 File Offset: 0x0007D4D8
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.vvvv_invalidCheck & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			Register register;
			if ((decoder.state.zs.flags & (StateFlags)decoder.is64bMode_and_W) != (StateFlags)0U)
			{
				instruction.InternalSetCodeNoCheck(this.code64);
				register = Register.RAX;
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code32);
				register = Register.EAX;
			}
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + register;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + this.baseReg;
				return;
			}
			decoder.SetInvalidInstruction();
		}

		// Token: 0x04003800 RID: 14336
		private readonly Register baseReg;

		// Token: 0x04003801 RID: 14337
		private readonly Code code32;

		// Token: 0x04003802 RID: 14338
		private readonly Code code64;
	}
}
