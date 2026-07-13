using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200075C RID: 1884
	internal sealed class OpCodeHandler_B_BM : OpCodeHandlerModRM
	{
		// Token: 0x06002495 RID: 9365 RVA: 0x0007CC94 File Offset: 0x0007AE94
		public OpCodeHandler_B_BM(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x06002496 RID: 9366 RVA: 0x0007CCAC File Offset: 0x0007AEAC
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
			instruction.Op0Register = (int)decoder.state.reg + Register.BND0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)decoder.state.rm + Register.BND0;
				if (decoder.state.rm > 3U || (decoder.state.zs.extraBaseRegisterBase & decoder.invalidCheckMask) != 0U)
				{
					decoder.SetInvalidInstruction();
					return;
				}
			}
			else
			{
				instruction.Op1Kind = OpKind.Memory;
				decoder.ReadOpMem_MPX(ref instruction);
			}
		}

		// Token: 0x0400379B RID: 14235
		private readonly Code code32;

		// Token: 0x0400379C RID: 14236
		private readonly Code code64;
	}
}
