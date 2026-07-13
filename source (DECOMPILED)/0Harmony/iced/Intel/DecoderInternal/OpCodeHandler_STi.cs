using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006C0 RID: 1728
	internal sealed class OpCodeHandler_STi : OpCodeHandlerModRM
	{
		// Token: 0x06002352 RID: 9042 RVA: 0x0007698A File Offset: 0x00074B8A
		public OpCodeHandler_STi(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002353 RID: 9043 RVA: 0x00076999 File Offset: 0x00074B99
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = Register.ST0 + (int)decoder.state.rm;
		}

		// Token: 0x04003691 RID: 13969
		private readonly Code code;
	}
}
