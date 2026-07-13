using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000719 RID: 1817
	internal sealed class OpCodeHandler_Yb_Reg : OpCodeHandler
	{
		// Token: 0x06002408 RID: 9224 RVA: 0x0007A2E7 File Offset: 0x000784E7
		public OpCodeHandler_Yb_Reg(Code code, Register reg)
		{
			this.code = code;
			this.reg = reg;
		}

		// Token: 0x06002409 RID: 9225 RVA: 0x0007A300 File Offset: 0x00078500
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = this.reg;
			if (decoder.state.addressSize == OpSize.Size64)
			{
				instruction.Op0Kind = OpKind.MemoryESRDI;
				return;
			}
			if (decoder.state.addressSize == OpSize.Size32)
			{
				instruction.Op0Kind = OpKind.MemoryESEDI;
				return;
			}
			instruction.Op0Kind = OpKind.MemoryESDI;
		}

		// Token: 0x04003733 RID: 14131
		private readonly Code code;

		// Token: 0x04003734 RID: 14132
		private readonly Register reg;
	}
}
