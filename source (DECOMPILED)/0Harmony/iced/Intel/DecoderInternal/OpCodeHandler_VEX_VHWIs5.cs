using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000784 RID: 1924
	internal sealed class OpCodeHandler_VEX_VHWIs5 : OpCodeHandlerModRM
	{
		// Token: 0x060024EA RID: 9450 RVA: 0x0007EB6B File Offset: 0x0007CD6B
		public OpCodeHandler_VEX_VHWIs5(Register baseReg, Code code)
		{
			this.baseReg = baseReg;
			this.code = code;
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x0007EB84 File Offset: 0x0007CD84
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
			uint num = decoder.ReadByte();
			instruction.Op3Register = (int)((num >> 4) & decoder.reg15Mask) + this.baseReg;
			instruction.InternalImmediate8 = num & 15U;
		}

		// Token: 0x040037F0 RID: 14320
		private readonly Register baseReg;

		// Token: 0x040037F1 RID: 14321
		private readonly Code code;
	}
}
