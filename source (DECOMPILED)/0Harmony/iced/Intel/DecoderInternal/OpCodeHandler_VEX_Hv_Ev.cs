using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000794 RID: 1940
	internal sealed class OpCodeHandler_VEX_Hv_Ev : OpCodeHandlerModRM
	{
		// Token: 0x0600250A RID: 9482 RVA: 0x0007F7FC File Offset: 0x0007D9FC
		public OpCodeHandler_VEX_Hv_Ev(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x0007F814 File Offset: 0x0007DA14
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
			instruction.Op0Register = (int)decoder.state.vvvv + register;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + register;
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003810 RID: 14352
		private readonly Code code32;

		// Token: 0x04003811 RID: 14353
		private readonly Code code64;
	}
}
