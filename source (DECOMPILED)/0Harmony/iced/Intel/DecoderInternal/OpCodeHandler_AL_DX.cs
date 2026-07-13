using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006D3 RID: 1747
	internal sealed class OpCodeHandler_AL_DX : OpCodeHandler
	{
		// Token: 0x06002376 RID: 9078 RVA: 0x00076EFE File Offset: 0x000750FE
		public OpCodeHandler_AL_DX(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002377 RID: 9079 RVA: 0x00076F0D File Offset: 0x0007510D
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = Register.AL;
			instruction.Op1Register = Register.DX;
		}

		// Token: 0x040036A4 RID: 13988
		private readonly Code code;
	}
}
