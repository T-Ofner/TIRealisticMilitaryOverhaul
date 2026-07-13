using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200074A RID: 1866
	internal sealed class OpCodeHandler_P_W : OpCodeHandlerModRM
	{
		// Token: 0x06002470 RID: 9328 RVA: 0x0007BFCA File Offset: 0x0007A1CA
		public OpCodeHandler_P_W(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002471 RID: 9329 RVA: 0x0007BFDC File Offset: 0x0007A1DC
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
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x0400377E RID: 14206
		private readonly Code code;
	}
}
