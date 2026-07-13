using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000792 RID: 1938
	internal sealed class OpCodeHandler_VEX_Gv_Ev_Gv : OpCodeHandlerModRM
	{
		// Token: 0x06002506 RID: 9478 RVA: 0x0007F64C File Offset: 0x0007D84C
		public OpCodeHandler_VEX_Gv_Ev_Gv(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x06002507 RID: 9479 RVA: 0x0007F664 File Offset: 0x0007D864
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
			instruction.Op2Register = (int)decoder.state.vvvv + register;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + register;
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x0400380C RID: 14348
		private readonly Code code32;

		// Token: 0x0400380D RID: 14349
		private readonly Code code64;
	}
}
