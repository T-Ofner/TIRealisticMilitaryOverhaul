using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200077D RID: 1917
	internal sealed class OpCodeHandler_VEX_WHV : OpCodeHandlerModRM
	{
		// Token: 0x060024DB RID: 9435 RVA: 0x0007E65A File Offset: 0x0007C85A
		public OpCodeHandler_VEX_WHV(Register baseReg, Code code)
		{
			this.baseReg = baseReg;
			this.codeR = code;
		}

		// Token: 0x060024DC RID: 9436 RVA: 0x0007E670 File Offset: 0x0007C870
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.codeR);
			instruction.Op0Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + this.baseReg;
			instruction.Op1Register = (int)decoder.state.vvvv + this.baseReg;
			instruction.Op2Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + this.baseReg;
		}

		// Token: 0x040037E0 RID: 14304
		private readonly Register baseReg;

		// Token: 0x040037E1 RID: 14305
		private readonly Code codeR;
	}
}
