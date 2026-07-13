using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200078C RID: 1932
	internal sealed class OpCodeHandler_VEX_G_VK : OpCodeHandlerModRM
	{
		// Token: 0x060024FA RID: 9466 RVA: 0x0007F10D File Offset: 0x0007D30D
		public OpCodeHandler_VEX_G_VK(Code code, Register gpr)
		{
			this.code = code;
			this.gpr = gpr;
		}

		// Token: 0x060024FB RID: 9467 RVA: 0x0007F124 File Offset: 0x0007D324
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.vvvv_invalidCheck & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + this.gpr;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)decoder.state.rm + Register.K0;
				return;
			}
			decoder.SetInvalidInstruction();
		}

		// Token: 0x040037FB RID: 14331
		private readonly Code code;

		// Token: 0x040037FC RID: 14332
		private readonly Register gpr;
	}
}
