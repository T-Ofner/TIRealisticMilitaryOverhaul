using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006E5 RID: 1765
	internal sealed class OpCodeHandler_Rv_32_64 : OpCodeHandlerModRM
	{
		// Token: 0x0600239D RID: 9117 RVA: 0x00077A2E File Offset: 0x00075C2E
		public OpCodeHandler_Rv_32_64(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x0600239E RID: 9118 RVA: 0x00077A44 File Offset: 0x00075C44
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
			instruction.Op0Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + register;
		}

		// Token: 0x040036C1 RID: 14017
		private readonly Code code32;

		// Token: 0x040036C2 RID: 14018
		private readonly Code code64;
	}
}
