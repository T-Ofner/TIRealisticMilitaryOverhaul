using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200071C RID: 1820
	internal sealed class OpCodeHandler_Reg_Xb : OpCodeHandler
	{
		// Token: 0x0600240E RID: 9230 RVA: 0x0007A482 File Offset: 0x00078682
		public OpCodeHandler_Reg_Xb(Code code, Register reg)
		{
			this.code = code;
			this.reg = reg;
		}

		// Token: 0x0600240F RID: 9231 RVA: 0x0007A498 File Offset: 0x00078698
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = this.reg;
			if (decoder.state.addressSize == OpSize.Size64)
			{
				instruction.Op1Kind = OpKind.MemorySegRSI;
				return;
			}
			if (decoder.state.addressSize == OpSize.Size32)
			{
				instruction.Op1Kind = OpKind.MemorySegESI;
				return;
			}
			instruction.Op1Kind = OpKind.MemorySegSI;
		}

		// Token: 0x04003738 RID: 14136
		private readonly Code code;

		// Token: 0x04003739 RID: 14137
		private readonly Register reg;
	}
}
