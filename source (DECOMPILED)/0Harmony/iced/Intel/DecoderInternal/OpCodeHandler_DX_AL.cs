using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006D4 RID: 1748
	internal sealed class OpCodeHandler_DX_AL : OpCodeHandler
	{
		// Token: 0x06002378 RID: 9080 RVA: 0x00076F2A File Offset: 0x0007512A
		public OpCodeHandler_DX_AL(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002379 RID: 9081 RVA: 0x00076F39 File Offset: 0x00075139
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = Register.DX;
			instruction.Op1Register = Register.AL;
		}

		// Token: 0x040036A5 RID: 13989
		private readonly Code code;
	}
}
