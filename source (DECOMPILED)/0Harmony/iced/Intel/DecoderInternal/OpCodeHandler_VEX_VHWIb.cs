using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000780 RID: 1920
	internal sealed class OpCodeHandler_VEX_VHWIb : OpCodeHandlerModRM
	{
		// Token: 0x060024E1 RID: 9441 RVA: 0x0007E823 File Offset: 0x0007CA23
		public OpCodeHandler_VEX_VHWIb(Register baseReg, Code code)
		{
			this.baseReg1 = baseReg;
			this.baseReg2 = baseReg;
			this.baseReg3 = baseReg;
			this.code = code;
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x0007E847 File Offset: 0x0007CA47
		public OpCodeHandler_VEX_VHWIb(Register baseReg1, Register baseReg2, Register baseReg3, Code code)
		{
			this.baseReg1 = baseReg1;
			this.baseReg2 = baseReg2;
			this.baseReg3 = baseReg3;
			this.code = code;
		}

		// Token: 0x060024E3 RID: 9443 RVA: 0x0007E86C File Offset: 0x0007CA6C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + this.baseReg1;
			instruction.Op1Register = (int)decoder.state.vvvv + this.baseReg2;
			if (decoder.state.mod == 3U)
			{
				instruction.Op2Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + this.baseReg3;
			}
			else
			{
				instruction.Op2Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction);
			}
			instruction.Op3Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x040037E6 RID: 14310
		private readonly Register baseReg1;

		// Token: 0x040037E7 RID: 14311
		private readonly Register baseReg2;

		// Token: 0x040037E8 RID: 14312
		private readonly Register baseReg3;

		// Token: 0x040037E9 RID: 14313
		private readonly Code code;
	}
}
