using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200074C RID: 1868
	internal sealed class OpCodeHandler_P_Ev : OpCodeHandlerModRM
	{
		// Token: 0x06002474 RID: 9332 RVA: 0x0007C0CA File Offset: 0x0007A2CA
		public OpCodeHandler_P_Ev(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x0007C0E0 File Offset: 0x0007A2E0
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			Register register;
			if ((decoder.state.zs.flags & StateFlags.W) != (StateFlags)0U)
			{
				instruction.InternalSetCodeNoCheck(this.code64);
				register = Register.RAX;
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code32);
				register = Register.EAX;
			}
			instruction.Op0Register = (int)decoder.state.reg + Register.MM0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + register;
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003780 RID: 14208
		private readonly Code code32;

		// Token: 0x04003781 RID: 14209
		private readonly Code code64;
	}
}
