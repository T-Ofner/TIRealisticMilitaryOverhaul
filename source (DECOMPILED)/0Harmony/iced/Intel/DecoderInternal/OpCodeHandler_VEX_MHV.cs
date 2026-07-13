using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200077F RID: 1919
	internal sealed class OpCodeHandler_VEX_MHV : OpCodeHandlerModRM
	{
		// Token: 0x060024DF RID: 9439 RVA: 0x0007E78B File Offset: 0x0007C98B
		public OpCodeHandler_VEX_MHV(Register baseReg, Code code)
		{
			this.baseReg = baseReg;
			this.code = code;
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x0007E7A4 File Offset: 0x0007C9A4
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = (int)decoder.state.vvvv + this.baseReg;
			instruction.Op2Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + this.baseReg;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040037E4 RID: 14308
		private readonly Register baseReg;

		// Token: 0x040037E5 RID: 14309
		private readonly Code code;
	}
}
