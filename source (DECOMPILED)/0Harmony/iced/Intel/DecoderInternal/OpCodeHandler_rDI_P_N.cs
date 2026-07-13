using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000742 RID: 1858
	internal sealed class OpCodeHandler_rDI_P_N : OpCodeHandlerModRM
	{
		// Token: 0x06002460 RID: 9312 RVA: 0x0007BBDC File Offset: 0x00079DDC
		public OpCodeHandler_rDI_P_N(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002461 RID: 9313 RVA: 0x0007BBEC File Offset: 0x00079DEC
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			if (decoder.state.addressSize == OpSize.Size64)
			{
				instruction.Op0Kind = OpKind.MemorySegRDI;
			}
			else if (decoder.state.addressSize == OpSize.Size32)
			{
				instruction.Op0Kind = OpKind.MemorySegEDI;
			}
			else
			{
				instruction.Op0Kind = OpKind.MemorySegDI;
			}
			instruction.Op1Register = (int)decoder.state.reg + Register.MM0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op2Register = (int)decoder.state.rm + Register.MM0;
				return;
			}
			decoder.SetInvalidInstruction();
		}

		// Token: 0x04003776 RID: 14198
		private readonly Code code;
	}
}
