using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200073F RID: 1855
	internal sealed class OpCodeHandler_VW : OpCodeHandlerModRM
	{
		// Token: 0x06002459 RID: 9305 RVA: 0x0007B9CA File Offset: 0x00079BCA
		public OpCodeHandler_VW(Code codeR, Code codeM)
		{
			this.codeR = codeR;
			this.codeM = codeM;
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x0007B9E0 File Offset: 0x00079BE0
		public OpCodeHandler_VW(Code code)
		{
			this.codeR = code;
			this.codeM = code;
		}

		// Token: 0x0600245B RID: 9307 RVA: 0x0007B9F8 File Offset: 0x00079BF8
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.XMM0;
			if (decoder.state.mod == 3U)
			{
				instruction.InternalSetCodeNoCheck(this.codeR);
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.XMM0;
				return;
			}
			instruction.InternalSetCodeNoCheck(this.codeM);
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003772 RID: 14194
		private readonly Code codeR;

		// Token: 0x04003773 RID: 14195
		private readonly Code codeM;
	}
}
