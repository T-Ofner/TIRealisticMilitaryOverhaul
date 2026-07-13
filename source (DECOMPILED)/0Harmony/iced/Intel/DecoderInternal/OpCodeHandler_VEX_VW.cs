using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200076F RID: 1903
	internal sealed class OpCodeHandler_VEX_VW : OpCodeHandlerModRM
	{
		// Token: 0x060024BB RID: 9403 RVA: 0x0007DABE File Offset: 0x0007BCBE
		public OpCodeHandler_VEX_VW(Register baseReg, Code code)
		{
			this.baseReg1 = baseReg;
			this.baseReg2 = baseReg;
			this.code = code;
		}

		// Token: 0x060024BC RID: 9404 RVA: 0x0007DADB File Offset: 0x0007BCDB
		public OpCodeHandler_VEX_VW(Register baseReg1, Register baseReg2, Code code)
		{
			this.baseReg1 = baseReg1;
			this.baseReg2 = baseReg2;
			this.code = code;
		}

		// Token: 0x060024BD RID: 9405 RVA: 0x0007DAF8 File Offset: 0x0007BCF8
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.vvvv_invalidCheck & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + this.baseReg1;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + this.baseReg2;
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040037BC RID: 14268
		private readonly Register baseReg1;

		// Token: 0x040037BD RID: 14269
		private readonly Register baseReg2;

		// Token: 0x040037BE RID: 14270
		private readonly Code code;
	}
}
