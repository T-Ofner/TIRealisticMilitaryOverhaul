using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006EE RID: 1774
	internal sealed class OpCodeHandler_Gd_Rd : OpCodeHandlerModRM
	{
		// Token: 0x060023AF RID: 9135 RVA: 0x000780AF File Offset: 0x000762AF
		public OpCodeHandler_Gd_Rd(Code code)
		{
			this.code = code;
		}

		// Token: 0x060023B0 RID: 9136 RVA: 0x000780C0 File Offset: 0x000762C0
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.EAX;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.EAX;
				return;
			}
			decoder.SetInvalidInstruction();
		}

		// Token: 0x040036D5 RID: 14037
		private readonly Code code;
	}
}
