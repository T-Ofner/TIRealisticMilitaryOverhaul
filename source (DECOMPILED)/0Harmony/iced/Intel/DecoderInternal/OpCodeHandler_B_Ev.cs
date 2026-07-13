using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200075E RID: 1886
	internal sealed class OpCodeHandler_B_Ev : OpCodeHandlerModRM
	{
		// Token: 0x06002499 RID: 9369 RVA: 0x0007CE6D File Offset: 0x0007B06D
		public OpCodeHandler_B_Ev(Code code32, Code code64, bool supportsRipRel)
		{
			this.code32 = code32;
			this.code64 = code64;
			this.ripRelMask = (supportsRipRel ? 0U : uint.MaxValue);
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x0007CE90 File Offset: 0x0007B090
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.state.reg > 3U || (decoder.state.zs.extraRegisterBase & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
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
			instruction.Op0Register = (int)decoder.state.reg + Register.BND0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + register;
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem_MPX(ref instruction);
			if ((this.ripRelMask & decoder.invalidCheckMask) != 0U && instruction.MemoryBase == Register.RIP)
			{
				decoder.SetInvalidInstruction();
			}
		}

		// Token: 0x0400379F RID: 14239
		private readonly Code code32;

		// Token: 0x040037A0 RID: 14240
		private readonly Code code64;

		// Token: 0x040037A1 RID: 14241
		private readonly uint ripRelMask;
	}
}
