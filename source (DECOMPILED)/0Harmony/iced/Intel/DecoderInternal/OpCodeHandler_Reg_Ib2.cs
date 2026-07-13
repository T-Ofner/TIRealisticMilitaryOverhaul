using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000732 RID: 1842
	internal sealed class OpCodeHandler_Reg_Ib2 : OpCodeHandler
	{
		// Token: 0x0600243A RID: 9274 RVA: 0x0007B1B9 File Offset: 0x000793B9
		public OpCodeHandler_Reg_Ib2(Code code16, Code code32)
		{
			this.code16 = code16;
			this.code32 = code32;
		}

		// Token: 0x0600243B RID: 9275 RVA: 0x0007B1D0 File Offset: 0x000793D0
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.Op1Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
			if (decoder.state.operandSize != OpSize.Size16)
			{
				instruction.InternalSetCodeNoCheck(this.code32);
				instruction.Op0Register = Register.EAX;
				return;
			}
			instruction.InternalSetCodeNoCheck(this.code16);
			instruction.Op0Register = Register.AX;
		}

		// Token: 0x0400375A RID: 14170
		private readonly Code code16;

		// Token: 0x0400375B RID: 14171
		private readonly Code code32;
	}
}
