using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000713 RID: 1811
	internal sealed class OpCodeHandler_Gv_Ma : OpCodeHandlerModRM
	{
		// Token: 0x060023FC RID: 9212 RVA: 0x00079D7D File Offset: 0x00077F7D
		public OpCodeHandler_Gv_Ma(Code code16, Code code32)
		{
			this.code16 = code16;
			this.code32 = code32;
		}

		// Token: 0x060023FD RID: 9213 RVA: 0x00079D94 File Offset: 0x00077F94
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.state.operandSize != OpSize.Size16)
			{
				instruction.InternalSetCodeNoCheck(this.code32);
				instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.EAX;
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code16);
				instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.AX;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003727 RID: 14119
		private readonly Code code16;

		// Token: 0x04003728 RID: 14120
		private readonly Code code32;
	}
}
