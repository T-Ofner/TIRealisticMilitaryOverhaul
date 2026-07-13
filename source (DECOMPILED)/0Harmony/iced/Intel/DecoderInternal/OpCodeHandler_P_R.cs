using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200074B RID: 1867
	internal sealed class OpCodeHandler_P_R : OpCodeHandlerModRM
	{
		// Token: 0x06002472 RID: 9330 RVA: 0x0007C050 File Offset: 0x0007A250
		public OpCodeHandler_P_R(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002473 RID: 9331 RVA: 0x0007C060 File Offset: 0x0007A260
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)decoder.state.reg + Register.MM0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.XMM0;
				return;
			}
			decoder.SetInvalidInstruction();
		}

		// Token: 0x0400377F RID: 14207
		private readonly Code code;
	}
}
