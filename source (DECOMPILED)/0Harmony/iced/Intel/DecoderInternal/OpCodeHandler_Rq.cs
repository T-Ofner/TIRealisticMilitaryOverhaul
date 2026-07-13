using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006E6 RID: 1766
	internal sealed class OpCodeHandler_Rq : OpCodeHandlerModRM
	{
		// Token: 0x0600239F RID: 9119 RVA: 0x00077A9D File Offset: 0x00075C9D
		public OpCodeHandler_Rq(Code code)
		{
			this.code = code;
		}

		// Token: 0x060023A0 RID: 9120 RVA: 0x00077AAC File Offset: 0x00075CAC
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.RAX;
		}

		// Token: 0x040036C3 RID: 14019
		private readonly Code code;
	}
}
