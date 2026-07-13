using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000745 RID: 1861
	internal sealed class OpCodeHandler_VQ : OpCodeHandlerModRM
	{
		// Token: 0x06002466 RID: 9318 RVA: 0x0007BD67 File Offset: 0x00079F67
		public OpCodeHandler_VQ(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002467 RID: 9319 RVA: 0x0007BD78 File Offset: 0x00079F78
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
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003779 RID: 14201
		private readonly Code code;
	}
}
