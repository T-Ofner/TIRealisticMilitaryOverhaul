using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000744 RID: 1860
	internal sealed class OpCodeHandler_MV : OpCodeHandlerModRM
	{
		// Token: 0x06002464 RID: 9316 RVA: 0x0007BCF3 File Offset: 0x00079EF3
		public OpCodeHandler_MV(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x0007BD04 File Offset: 0x00079F04
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.XMM0;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003778 RID: 14200
		private readonly Code code;
	}
}
