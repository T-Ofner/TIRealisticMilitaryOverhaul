using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000779 RID: 1913
	internal sealed class OpCodeHandler_VEX_WVIb : OpCodeHandlerModRM
	{
		// Token: 0x060024D1 RID: 9425 RVA: 0x0007E29B File Offset: 0x0007C49B
		public OpCodeHandler_VEX_WVIb(Register baseReg1, Register baseReg2, Code code)
		{
			this.baseReg1 = baseReg1;
			this.baseReg2 = baseReg2;
			this.code = code;
		}

		// Token: 0x060024D2 RID: 9426 RVA: 0x0007E2B8 File Offset: 0x0007C4B8
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.vvvv_invalidCheck & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			if (decoder.state.mod == 3U)
			{
				instruction.Op0Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + this.baseReg1;
			}
			else
			{
				instruction.Op0Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction);
			}
			instruction.Op1Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + this.baseReg2;
			instruction.Op2Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x040037D3 RID: 14291
		private readonly Register baseReg1;

		// Token: 0x040037D4 RID: 14292
		private readonly Register baseReg2;

		// Token: 0x040037D5 RID: 14293
		private readonly Code code;
	}
}
