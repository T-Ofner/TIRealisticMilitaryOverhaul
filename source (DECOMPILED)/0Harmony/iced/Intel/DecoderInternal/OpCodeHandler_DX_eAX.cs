using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000735 RID: 1845
	internal sealed class OpCodeHandler_DX_eAX : OpCodeHandler
	{
		// Token: 0x06002440 RID: 9280 RVA: 0x0007B2E8 File Offset: 0x000794E8
		public OpCodeHandler_DX_eAX(Code code16, Code code32)
		{
			this.code16 = code16;
			this.code32 = code32;
		}

		// Token: 0x06002441 RID: 9281 RVA: 0x0007B2FE File Offset: 0x000794FE
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.Op0Register = Register.DX;
			if (decoder.state.operandSize != OpSize.Size16)
			{
				instruction.InternalSetCodeNoCheck(this.code32);
				instruction.Op1Register = Register.EAX;
				return;
			}
			instruction.InternalSetCodeNoCheck(this.code16);
			instruction.Op1Register = Register.AX;
		}

		// Token: 0x04003760 RID: 14176
		private readonly Code code16;

		// Token: 0x04003761 RID: 14177
		private readonly Code code32;
	}
}
