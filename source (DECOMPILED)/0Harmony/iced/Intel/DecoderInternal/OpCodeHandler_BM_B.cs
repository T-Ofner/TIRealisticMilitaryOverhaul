using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200075D RID: 1885
	internal sealed class OpCodeHandler_BM_B : OpCodeHandlerModRM
	{
		// Token: 0x06002497 RID: 9367 RVA: 0x0007CD81 File Offset: 0x0007AF81
		public OpCodeHandler_BM_B(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x0007CD98 File Offset: 0x0007AF98
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.state.reg > 3U || (decoder.state.zs.extraRegisterBase & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			if (decoder.is64bMode)
			{
				instruction.InternalSetCodeNoCheck(this.code64);
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code32);
			}
			instruction.Op1Register = (int)decoder.state.reg + Register.BND0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op0Register = (int)decoder.state.rm + Register.BND0;
				if (decoder.state.rm > 3U || (decoder.state.zs.extraBaseRegisterBase & decoder.invalidCheckMask) != 0U)
				{
					decoder.SetInvalidInstruction();
					return;
				}
			}
			else
			{
				instruction.Op0Kind = OpKind.Memory;
				decoder.ReadOpMem_MPX(ref instruction);
			}
		}

		// Token: 0x0400379D RID: 14237
		private readonly Code code32;

		// Token: 0x0400379E RID: 14238
		private readonly Code code64;
	}
}
