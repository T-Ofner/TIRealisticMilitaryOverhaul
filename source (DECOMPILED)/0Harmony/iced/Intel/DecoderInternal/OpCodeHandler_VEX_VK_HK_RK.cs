using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000786 RID: 1926
	internal sealed class OpCodeHandler_VEX_VK_HK_RK : OpCodeHandlerModRM
	{
		// Token: 0x060024EE RID: 9454 RVA: 0x0007ED33 File Offset: 0x0007CF33
		public OpCodeHandler_VEX_VK_HK_RK(Code code)
		{
			this.code = code;
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x0007ED44 File Offset: 0x0007CF44
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.invalidCheckMask != 0U && (decoder.state.vvvv > 7U || decoder.state.zs.extraRegisterBase != 0U))
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)decoder.state.reg + Register.K0;
			instruction.Op1Register = (int)(decoder.state.vvvv & 7U) + Register.K0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op2Register = (int)decoder.state.rm + Register.K0;
				return;
			}
			decoder.SetInvalidInstruction();
		}

		// Token: 0x040037F4 RID: 14324
		private readonly Code code;
	}
}
