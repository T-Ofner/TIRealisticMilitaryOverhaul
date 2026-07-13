using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000776 RID: 1910
	internal sealed class OpCodeHandler_VEX_RdRq : OpCodeHandlerModRM
	{
		// Token: 0x060024CA RID: 9418 RVA: 0x0007DFB8 File Offset: 0x0007C1B8
		public OpCodeHandler_VEX_RdRq(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x0007DFD0 File Offset: 0x0007C1D0
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.vvvv_invalidCheck & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			if ((decoder.state.zs.flags & (StateFlags)decoder.is64bMode_and_W) != (StateFlags)0U)
			{
				instruction.InternalSetCodeNoCheck(this.code64);
				instruction.Op0Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.RAX;
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code32);
				instruction.Op0Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.EAX;
			}
			if (decoder.state.mod != 3U)
			{
				decoder.SetInvalidInstruction();
			}
		}

		// Token: 0x040037CB RID: 14283
		private readonly Code code32;

		// Token: 0x040037CC RID: 14284
		private readonly Code code64;
	}
}
