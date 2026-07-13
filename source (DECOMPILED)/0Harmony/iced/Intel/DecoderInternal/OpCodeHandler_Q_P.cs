using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000747 RID: 1863
	internal sealed class OpCodeHandler_Q_P : OpCodeHandlerModRM
	{
		// Token: 0x0600246A RID: 9322 RVA: 0x0007BE62 File Offset: 0x0007A062
		public OpCodeHandler_Q_P(Code code)
		{
			this.code = code;
		}

		// Token: 0x0600246B RID: 9323 RVA: 0x0007BE74 File Offset: 0x0007A074
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = (int)decoder.state.reg + Register.MM0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op0Register = (int)decoder.state.rm + Register.MM0;
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x0400377B RID: 14203
		private readonly Code code;
	}
}
