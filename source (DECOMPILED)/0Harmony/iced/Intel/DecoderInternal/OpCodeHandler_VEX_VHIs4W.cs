using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000783 RID: 1923
	internal sealed class OpCodeHandler_VEX_VHIs4W : OpCodeHandlerModRM
	{
		// Token: 0x060024E8 RID: 9448 RVA: 0x0007EA93 File Offset: 0x0007CC93
		public OpCodeHandler_VEX_VHIs4W(Register baseReg, Code code)
		{
			this.baseReg = baseReg;
			this.code = code;
		}

		// Token: 0x060024E9 RID: 9449 RVA: 0x0007EAAC File Offset: 0x0007CCAC
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + this.baseReg;
			instruction.Op1Register = (int)decoder.state.vvvv + this.baseReg;
			if (decoder.state.mod == 3U)
			{
				instruction.Op3Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + this.baseReg;
			}
			else
			{
				instruction.Op3Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction);
			}
			instruction.Op2Register = (int)((decoder.ReadByte() >> 4) & decoder.reg15Mask) + this.baseReg;
		}

		// Token: 0x040037EE RID: 14318
		private readonly Register baseReg;

		// Token: 0x040037EF RID: 14319
		private readonly Code code;
	}
}
