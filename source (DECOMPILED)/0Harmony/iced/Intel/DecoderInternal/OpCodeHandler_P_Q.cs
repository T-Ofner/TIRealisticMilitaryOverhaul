using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000746 RID: 1862
	internal sealed class OpCodeHandler_P_Q : OpCodeHandlerModRM
	{
		// Token: 0x06002468 RID: 9320 RVA: 0x0007BDEC File Offset: 0x00079FEC
		public OpCodeHandler_P_Q(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002469 RID: 9321 RVA: 0x0007BDFC File Offset: 0x00079FFC
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)decoder.state.reg + Register.MM0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)decoder.state.rm + Register.MM0;
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x0400377A RID: 14202
		private readonly Code code;
	}
}
