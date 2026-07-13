using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000782 RID: 1922
	internal sealed class OpCodeHandler_VEX_VHWIs4 : OpCodeHandlerModRM
	{
		// Token: 0x060024E6 RID: 9446 RVA: 0x0007E9BB File Offset: 0x0007CBBB
		public OpCodeHandler_VEX_VHWIs4(Register baseReg, Code code)
		{
			this.baseReg = baseReg;
			this.code = code;
		}

		// Token: 0x060024E7 RID: 9447 RVA: 0x0007E9D4 File Offset: 0x0007CBD4
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + this.baseReg;
			instruction.Op1Register = (int)decoder.state.vvvv + this.baseReg;
			if (decoder.state.mod == 3U)
			{
				instruction.Op2Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + this.baseReg;
			}
			else
			{
				instruction.Op2Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction);
			}
			instruction.Op3Register = (int)((decoder.ReadByte() >> 4) & decoder.reg15Mask) + this.baseReg;
		}

		// Token: 0x040037EC RID: 14316
		private readonly Register baseReg;

		// Token: 0x040037ED RID: 14317
		private readonly Code code;
	}
}
