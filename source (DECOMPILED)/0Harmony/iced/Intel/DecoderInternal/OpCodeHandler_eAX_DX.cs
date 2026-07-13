using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000734 RID: 1844
	internal sealed class OpCodeHandler_eAX_DX : OpCodeHandler
	{
		// Token: 0x0600243E RID: 9278 RVA: 0x0007B292 File Offset: 0x00079492
		public OpCodeHandler_eAX_DX(Code code16, Code code32)
		{
			this.code16 = code16;
			this.code32 = code32;
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x0007B2A8 File Offset: 0x000794A8
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.Op1Register = Register.DX;
			if (decoder.state.operandSize != OpSize.Size16)
			{
				instruction.InternalSetCodeNoCheck(this.code32);
				instruction.Op0Register = Register.EAX;
				return;
			}
			instruction.InternalSetCodeNoCheck(this.code16);
			instruction.Op0Register = Register.AX;
		}

		// Token: 0x0400375E RID: 14174
		private readonly Code code16;

		// Token: 0x0400375F RID: 14175
		private readonly Code code32;
	}
}
