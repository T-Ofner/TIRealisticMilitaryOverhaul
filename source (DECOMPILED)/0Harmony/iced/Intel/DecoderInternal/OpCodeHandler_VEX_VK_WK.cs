using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000789 RID: 1929
	internal sealed class OpCodeHandler_VEX_VK_WK : OpCodeHandlerModRM
	{
		// Token: 0x060024F4 RID: 9460 RVA: 0x0007EF2B File Offset: 0x0007D12B
		public OpCodeHandler_VEX_VK_WK(Code code)
		{
			this.code = code;
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x0007EF3C File Offset: 0x0007D13C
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
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040037F7 RID: 14327
		private readonly Code code;
	}
}
