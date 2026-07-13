using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200079B RID: 1947
	internal sealed class OpCodeHandler_VEX_VT : OpCodeHandlerModRM
	{
		// Token: 0x06002518 RID: 9496 RVA: 0x0007FD8F File Offset: 0x0007DF8F
		public OpCodeHandler_VEX_VT(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002519 RID: 9497 RVA: 0x0007FDA0 File Offset: 0x0007DFA0
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (((decoder.state.vvvv_invalidCheck | decoder.state.zs.extraRegisterBase) & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)decoder.state.reg + Register.TMM0;
		}

		// Token: 0x0400381D RID: 14365
		private readonly Code code;
	}
}
