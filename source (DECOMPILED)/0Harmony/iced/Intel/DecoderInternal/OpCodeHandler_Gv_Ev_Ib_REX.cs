using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000716 RID: 1814
	internal sealed class OpCodeHandler_Gv_Ev_Ib_REX : OpCodeHandlerModRM
	{
		// Token: 0x06002402 RID: 9218 RVA: 0x0007A00C File Offset: 0x0007820C
		public OpCodeHandler_Gv_Ev_Ib_REX(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x06002403 RID: 9219 RVA: 0x0007A024 File Offset: 0x00078224
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.zs.flags & StateFlags.W) != (StateFlags)0U)
			{
				instruction.InternalSetCodeNoCheck(this.code64);
				instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.RAX;
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code32);
				instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.EAX;
			}
			instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.XMM0;
			instruction.Op2Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x0400372C RID: 14124
		private readonly Code code32;

		// Token: 0x0400372D RID: 14125
		private readonly Code code64;
	}
}
