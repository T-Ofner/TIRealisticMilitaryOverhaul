using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006EC RID: 1772
	internal sealed class OpCodeHandler_Ms : OpCodeHandlerModRM
	{
		// Token: 0x060023AB RID: 9131 RVA: 0x00077F71 File Offset: 0x00076171
		public OpCodeHandler_Ms(Code code16, Code code32, Code code64)
		{
			this.code16 = code16;
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x060023AC RID: 9132 RVA: 0x00077F90 File Offset: 0x00076190
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.is64bMode)
			{
				instruction.InternalSetCodeNoCheck(this.code64);
			}
			else if (decoder.state.operandSize == OpSize.Size32)
			{
				instruction.InternalSetCodeNoCheck(this.code32);
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code16);
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040036D1 RID: 14033
		private readonly Code code16;

		// Token: 0x040036D2 RID: 14034
		private readonly Code code32;

		// Token: 0x040036D3 RID: 14035
		private readonly Code code64;
	}
}
