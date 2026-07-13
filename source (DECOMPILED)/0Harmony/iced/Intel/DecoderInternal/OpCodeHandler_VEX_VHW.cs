using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200077B RID: 1915
	internal sealed class OpCodeHandler_VEX_VHW : OpCodeHandlerModRM
	{
		// Token: 0x060024D5 RID: 9429 RVA: 0x0007E470 File Offset: 0x0007C670
		public OpCodeHandler_VEX_VHW(Register baseReg, Code codeR, Code codeM)
		{
			this.baseReg1 = baseReg;
			this.baseReg2 = baseReg;
			this.baseReg3 = baseReg;
			this.codeR = codeR;
			this.codeM = codeM;
		}

		// Token: 0x060024D6 RID: 9430 RVA: 0x0007E49B File Offset: 0x0007C69B
		public OpCodeHandler_VEX_VHW(Register baseReg, Code code)
		{
			this.baseReg1 = baseReg;
			this.baseReg2 = baseReg;
			this.baseReg3 = baseReg;
			this.codeR = code;
			this.codeM = code;
		}

		// Token: 0x060024D7 RID: 9431 RVA: 0x0007E4C6 File Offset: 0x0007C6C6
		public OpCodeHandler_VEX_VHW(Register baseReg1, Register baseReg2, Register baseReg3, Code code)
		{
			this.baseReg1 = baseReg1;
			this.baseReg2 = baseReg2;
			this.baseReg3 = baseReg3;
			this.codeR = code;
			this.codeM = code;
		}

		// Token: 0x060024D8 RID: 9432 RVA: 0x0007E4F4 File Offset: 0x0007C6F4
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + this.baseReg1;
			instruction.Op1Register = (int)decoder.state.vvvv + this.baseReg2;
			if (decoder.state.mod == 3U)
			{
				instruction.InternalSetCodeNoCheck(this.codeR);
				instruction.Op2Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + this.baseReg3;
				return;
			}
			instruction.InternalSetCodeNoCheck(this.codeM);
			instruction.Op2Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040037D9 RID: 14297
		private readonly Register baseReg1;

		// Token: 0x040037DA RID: 14298
		private readonly Register baseReg2;

		// Token: 0x040037DB RID: 14299
		private readonly Register baseReg3;

		// Token: 0x040037DC RID: 14300
		private readonly Code codeR;

		// Token: 0x040037DD RID: 14301
		private readonly Code codeM;
	}
}
