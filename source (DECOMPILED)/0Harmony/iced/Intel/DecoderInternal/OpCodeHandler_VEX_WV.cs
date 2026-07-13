using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000772 RID: 1906
	internal sealed class OpCodeHandler_VEX_WV : OpCodeHandlerModRM
	{
		// Token: 0x060024C2 RID: 9410 RVA: 0x0007DD5C File Offset: 0x0007BF5C
		public OpCodeHandler_VEX_WV(Register baseReg, Code code)
		{
			this.baseReg1 = baseReg;
			this.baseReg2 = baseReg;
			this.code = code;
		}

		// Token: 0x060024C3 RID: 9411 RVA: 0x0007DD7C File Offset: 0x0007BF7C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.vvvv_invalidCheck & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + this.baseReg1;
			if (decoder.state.mod == 3U)
			{
				instruction.Op0Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + this.baseReg2;
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040037C3 RID: 14275
		private readonly Register baseReg1;

		// Token: 0x040037C4 RID: 14276
		private readonly Register baseReg2;

		// Token: 0x040037C5 RID: 14277
		private readonly Code code;
	}
}
