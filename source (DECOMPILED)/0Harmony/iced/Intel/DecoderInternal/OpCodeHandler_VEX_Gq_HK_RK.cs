using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200079D RID: 1949
	internal sealed class OpCodeHandler_VEX_Gq_HK_RK : OpCodeHandlerModRM
	{
		// Token: 0x0600251C RID: 9500 RVA: 0x0007FF1A File Offset: 0x0007E11A
		public OpCodeHandler_VEX_Gq_HK_RK(Code code)
		{
			this.code = code;
		}

		// Token: 0x0600251D RID: 9501 RVA: 0x0007FF2C File Offset: 0x0007E12C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.invalidCheckMask != 0U && decoder.state.vvvv > 7U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.RAX;
			instruction.Op1Register = (int)(decoder.state.vvvv & 7U) + Register.K0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op2Register = (int)decoder.state.rm + Register.K0;
				return;
			}
			decoder.SetInvalidInstruction();
		}

		// Token: 0x0400381F RID: 14367
		private readonly Code code;
	}
}
