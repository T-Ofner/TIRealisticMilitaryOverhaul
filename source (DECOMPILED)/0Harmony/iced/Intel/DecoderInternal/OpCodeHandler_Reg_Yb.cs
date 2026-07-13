using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200071F RID: 1823
	internal sealed class OpCodeHandler_Reg_Yb : OpCodeHandler
	{
		// Token: 0x06002414 RID: 9236 RVA: 0x0007A61A File Offset: 0x0007881A
		public OpCodeHandler_Reg_Yb(Code code, Register reg)
		{
			this.code = code;
			this.reg = reg;
		}

		// Token: 0x06002415 RID: 9237 RVA: 0x0007A630 File Offset: 0x00078830
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = this.reg;
			if (decoder.state.addressSize == OpSize.Size64)
			{
				instruction.Op1Kind = OpKind.MemoryESRDI;
				return;
			}
			if (decoder.state.addressSize == OpSize.Size32)
			{
				instruction.Op1Kind = OpKind.MemoryESEDI;
				return;
			}
			instruction.Op1Kind = OpKind.MemoryESDI;
		}

		// Token: 0x0400373D RID: 14141
		private readonly Code code;

		// Token: 0x0400373E RID: 14142
		private readonly Register reg;
	}
}
