using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000717 RID: 1815
	internal sealed class OpCodeHandler_Gv_Ev_32_64 : OpCodeHandlerModRM
	{
		// Token: 0x06002404 RID: 9220 RVA: 0x0007A0E5 File Offset: 0x000782E5
		public OpCodeHandler_Gv_Ev_32_64(Code code32, Code code64, bool allowReg, bool allowMem)
		{
			this.code32 = code32;
			this.code64 = code64;
			this.disallowMem = (allowMem ? 0U : uint.MaxValue);
			this.disallowReg = (allowReg ? 0U : uint.MaxValue);
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x0007A118 File Offset: 0x00078318
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			Register register;
			if (decoder.is64bMode)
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
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + register;
				if ((this.disallowReg & decoder.invalidCheckMask) != 0U)
				{
					decoder.SetInvalidInstruction();
					return;
				}
			}
			else
			{
				if ((this.disallowMem & decoder.invalidCheckMask) != 0U)
				{
					decoder.SetInvalidInstruction();
				}
				instruction.Op1Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction);
			}
		}

		// Token: 0x0400372E RID: 14126
		private readonly Code code32;

		// Token: 0x0400372F RID: 14127
		private readonly Code code64;

		// Token: 0x04003730 RID: 14128
		private readonly uint disallowReg;

		// Token: 0x04003731 RID: 14129
		private readonly uint disallowMem;
	}
}
