using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006BF RID: 1727
	internal sealed class OpCodeHandler_STi_ST : OpCodeHandlerModRM
	{
		// Token: 0x06002350 RID: 9040 RVA: 0x0007694B File Offset: 0x00074B4B
		public OpCodeHandler_STi_ST(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002351 RID: 9041 RVA: 0x0007695A File Offset: 0x00074B5A
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = Register.ST0 + (int)decoder.state.rm;
			instruction.Op1Register = Register.ST0;
		}

		// Token: 0x04003690 RID: 13968
		private readonly Code code;
	}
}
