using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000740 RID: 1856
	internal sealed class OpCodeHandler_WV : OpCodeHandlerModRM
	{
		// Token: 0x0600245C RID: 9308 RVA: 0x0007BA86 File Offset: 0x00079C86
		public OpCodeHandler_WV(Code code)
		{
			this.code = code;
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x0007BA98 File Offset: 0x00079C98
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.XMM0;
			if (decoder.state.mod < 3U)
			{
				instruction.Op0Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction);
				return;
			}
			instruction.Op0Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.XMM0;
		}

		// Token: 0x04003774 RID: 14196
		private readonly Code code;
	}
}
