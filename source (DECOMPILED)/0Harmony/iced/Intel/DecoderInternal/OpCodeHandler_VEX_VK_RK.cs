using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000787 RID: 1927
	internal sealed class OpCodeHandler_VEX_VK_RK : OpCodeHandlerModRM
	{
		// Token: 0x060024F0 RID: 9456 RVA: 0x0007EDE7 File Offset: 0x0007CFE7
		public OpCodeHandler_VEX_VK_RK(Code code)
		{
			this.code = code;
		}

		// Token: 0x060024F1 RID: 9457 RVA: 0x0007EDF8 File Offset: 0x0007CFF8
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
				instruction.Op1Register = (int)decoder.state.rm + Register.K0;
				return;
			}
			decoder.SetInvalidInstruction();
		}

		// Token: 0x040037F5 RID: 14325
		private readonly Code code;
	}
}
