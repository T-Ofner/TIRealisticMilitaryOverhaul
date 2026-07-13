using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200078A RID: 1930
	internal sealed class OpCodeHandler_VEX_M_VK : OpCodeHandlerModRM
	{
		// Token: 0x060024F6 RID: 9462 RVA: 0x0007EFCD File Offset: 0x0007D1CD
		public OpCodeHandler_VEX_M_VK(Code code)
		{
			this.code = code;
		}

		// Token: 0x060024F7 RID: 9463 RVA: 0x0007EFDC File Offset: 0x0007D1DC
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (((decoder.state.vvvv_invalidCheck | decoder.state.zs.extraRegisterBase) & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = (int)decoder.state.reg + Register.K0;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040037F8 RID: 14328
		private readonly Code code;
	}
}
