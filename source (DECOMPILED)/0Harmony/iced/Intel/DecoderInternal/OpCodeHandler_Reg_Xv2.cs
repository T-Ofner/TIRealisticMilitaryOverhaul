using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200071E RID: 1822
	internal sealed class OpCodeHandler_Reg_Xv2 : OpCodeHandler
	{
		// Token: 0x06002412 RID: 9234 RVA: 0x0007A587 File Offset: 0x00078787
		public OpCodeHandler_Reg_Xv2(Code code16, Code code32)
		{
			this.code16 = code16;
			this.code32 = code32;
		}

		// Token: 0x06002413 RID: 9235 RVA: 0x0007A5A0 File Offset: 0x000787A0
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.state.operandSize != OpSize.Size16)
			{
				instruction.InternalSetCodeNoCheck(this.code32);
				instruction.Op0Register = Register.DX;
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code16);
				instruction.Op0Register = Register.DX;
			}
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

		// Token: 0x0400373B RID: 14139
		private readonly Code code16;

		// Token: 0x0400373C RID: 14140
		private readonly Code code32;
	}
}
