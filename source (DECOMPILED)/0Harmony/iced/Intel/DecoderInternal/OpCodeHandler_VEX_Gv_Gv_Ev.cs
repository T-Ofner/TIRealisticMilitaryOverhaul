using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000791 RID: 1937
	internal sealed class OpCodeHandler_VEX_Gv_Gv_Ev : OpCodeHandlerModRM
	{
		// Token: 0x06002504 RID: 9476 RVA: 0x0007F576 File Offset: 0x0007D776
		public OpCodeHandler_VEX_Gv_Gv_Ev(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x06002505 RID: 9477 RVA: 0x0007F58C File Offset: 0x0007D78C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			Register register;
			if ((decoder.state.zs.flags & (StateFlags)decoder.is64bMode_and_W) != (StateFlags)0U)
			{
				instruction.InternalSetCodeNoCheck(this.code64);
				register = Register.RAX;
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code32);
				register = Register.EAX;
			}
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + register;
			instruction.Op1Register = (int)decoder.state.vvvv + register;
			if (decoder.state.mod == 3U)
			{
				instruction.Op2Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + register;
				return;
			}
			instruction.Op2Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x0400380A RID: 14346
		private readonly Code code32;

		// Token: 0x0400380B RID: 14347
		private readonly Code code64;
	}
}
