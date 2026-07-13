using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200074E RID: 1870
	internal sealed class OpCodeHandler_Ev_P : OpCodeHandlerModRM
	{
		// Token: 0x06002478 RID: 9336 RVA: 0x0007C24B File Offset: 0x0007A44B
		public OpCodeHandler_Ev_P(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x06002479 RID: 9337 RVA: 0x0007C264 File Offset: 0x0007A464
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.Op1Register = (int)decoder.state.reg + Register.MM0;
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
			if (decoder.state.mod == 3U)
			{
				instruction.Op0Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + register;
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003784 RID: 14212
		private readonly Code code32;

		// Token: 0x04003785 RID: 14213
		private readonly Code code64;
	}
}
