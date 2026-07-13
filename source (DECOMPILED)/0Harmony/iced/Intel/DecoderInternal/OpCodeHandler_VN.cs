using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000762 RID: 1890
	internal sealed class OpCodeHandler_VN : OpCodeHandlerModRM
	{
		// Token: 0x060024A1 RID: 9377 RVA: 0x0007D20F File Offset: 0x0007B40F
		public OpCodeHandler_VN(Code code)
		{
			this.code = code;
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x0007D220 File Offset: 0x0007B420
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.XMM0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)decoder.state.rm + Register.MM0;
				return;
			}
			decoder.SetInvalidInstruction();
		}

		// Token: 0x040037A8 RID: 14248
		private readonly Code code;
	}
}
