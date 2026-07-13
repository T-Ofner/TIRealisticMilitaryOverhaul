using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000741 RID: 1857
	internal sealed class OpCodeHandler_rDI_VX_RX : OpCodeHandlerModRM
	{
		// Token: 0x0600245E RID: 9310 RVA: 0x0007BB1A File Offset: 0x00079D1A
		public OpCodeHandler_rDI_VX_RX(Code code)
		{
			this.code = code;
		}

		// Token: 0x0600245F RID: 9311 RVA: 0x0007BB2C File Offset: 0x00079D2C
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
			instruction.Op1Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.XMM0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op2Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.XMM0;
				return;
			}
			decoder.SetInvalidInstruction();
		}

		// Token: 0x04003775 RID: 14197
		private readonly Code code;
	}
}
