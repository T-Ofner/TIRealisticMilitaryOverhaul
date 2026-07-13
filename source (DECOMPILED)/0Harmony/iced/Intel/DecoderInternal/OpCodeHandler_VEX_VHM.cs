using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200077E RID: 1918
	internal sealed class OpCodeHandler_VEX_VHM : OpCodeHandlerModRM
	{
		// Token: 0x060024DD RID: 9437 RVA: 0x0007E6F3 File Offset: 0x0007C8F3
		public OpCodeHandler_VEX_VHM(Register baseReg, Code code)
		{
			this.baseReg = baseReg;
			this.code = code;
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x0007E70C File Offset: 0x0007C90C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + this.baseReg;
			instruction.Op1Register = (int)decoder.state.vvvv + this.baseReg;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op2Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040037E2 RID: 14306
		private readonly Register baseReg;

		// Token: 0x040037E3 RID: 14307
		private readonly Code code;
	}
}
