using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200077C RID: 1916
	internal sealed class OpCodeHandler_VEX_VWH : OpCodeHandlerModRM
	{
		// Token: 0x060024D9 RID: 9433 RVA: 0x0007E5A2 File Offset: 0x0007C7A2
		public OpCodeHandler_VEX_VWH(Register baseReg, Code code)
		{
			this.baseReg = baseReg;
			this.code = code;
		}

		// Token: 0x060024DA RID: 9434 RVA: 0x0007E5B8 File Offset: 0x0007C7B8
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + this.baseReg;
			instruction.Op2Register = (int)decoder.state.vvvv + this.baseReg;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + this.baseReg;
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040037DE RID: 14302
		private readonly Register baseReg;

		// Token: 0x040037DF RID: 14303
		private readonly Code code;
	}
}
