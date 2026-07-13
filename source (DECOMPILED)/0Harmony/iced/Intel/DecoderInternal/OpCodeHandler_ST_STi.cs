using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006BE RID: 1726
	internal sealed class OpCodeHandler_ST_STi : OpCodeHandlerModRM
	{
		// Token: 0x0600234E RID: 9038 RVA: 0x0007690C File Offset: 0x00074B0C
		public OpCodeHandler_ST_STi(Code code)
		{
			this.code = code;
		}

		// Token: 0x0600234F RID: 9039 RVA: 0x0007691B File Offset: 0x00074B1B
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = Register.ST0;
			instruction.Op1Register = Register.ST0 + (int)decoder.state.rm;
		}

		// Token: 0x0400368F RID: 13967
		private readonly Code code;
	}
}
