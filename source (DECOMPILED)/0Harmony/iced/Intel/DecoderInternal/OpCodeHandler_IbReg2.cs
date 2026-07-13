using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000733 RID: 1843
	internal sealed class OpCodeHandler_IbReg2 : OpCodeHandler
	{
		// Token: 0x0600243C RID: 9276 RVA: 0x0007B226 File Offset: 0x00079426
		public OpCodeHandler_IbReg2(Code code16, Code code32)
		{
			this.code16 = code16;
			this.code32 = code32;
		}

		// Token: 0x0600243D RID: 9277 RVA: 0x0007B23C File Offset: 0x0007943C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.Op0Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
			if (decoder.state.operandSize != OpSize.Size16)
			{
				instruction.InternalSetCodeNoCheck(this.code32);
				instruction.Op1Register = Register.EAX;
				return;
			}
			instruction.InternalSetCodeNoCheck(this.code16);
			instruction.Op1Register = Register.AX;
		}

		// Token: 0x0400375C RID: 14172
		private readonly Code code16;

		// Token: 0x0400375D RID: 14173
		private readonly Code code32;
	}
}
