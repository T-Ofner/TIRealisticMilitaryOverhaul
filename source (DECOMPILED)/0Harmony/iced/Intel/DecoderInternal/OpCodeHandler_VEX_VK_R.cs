using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200078B RID: 1931
	internal sealed class OpCodeHandler_VEX_VK_R : OpCodeHandlerModRM
	{
		// Token: 0x060024F8 RID: 9464 RVA: 0x0007F05C File Offset: 0x0007D25C
		public OpCodeHandler_VEX_VK_R(Code code, Register gpr)
		{
			this.code = code;
			this.gpr = gpr;
		}

		// Token: 0x060024F9 RID: 9465 RVA: 0x0007F074 File Offset: 0x0007D274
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
				return;
			}
			decoder.SetInvalidInstruction();
		}

		// Token: 0x040037F9 RID: 14329
		private readonly Code code;

		// Token: 0x040037FA RID: 14330
		private readonly Register gpr;
	}
}
