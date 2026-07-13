using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000793 RID: 1939
	internal sealed class OpCodeHandler_VEX_Ev_Gv_Gv : OpCodeHandlerModRM
	{
		// Token: 0x06002508 RID: 9480 RVA: 0x0007F724 File Offset: 0x0007D924
		public OpCodeHandler_VEX_Ev_Gv_Gv(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x06002509 RID: 9481 RVA: 0x0007F73C File Offset: 0x0007D93C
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
			instruction.Op1Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + register;
			instruction.Op2Register = (int)decoder.state.vvvv + register;
			if (decoder.state.mod == 3U)
			{
				instruction.Op0Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + register;
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x0400380E RID: 14350
		private readonly Code code32;

		// Token: 0x0400380F RID: 14351
		private readonly Code code64;
	}
}
