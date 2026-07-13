using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006AF RID: 1711
	internal sealed class OpCodeHandler_EVEX_WkHV : OpCodeHandlerModRM
	{
		// Token: 0x0600232E RID: 9006 RVA: 0x000758E0 File Offset: 0x00073AE0
		public OpCodeHandler_EVEX_WkHV(Register baseReg, Code code)
		{
			this.baseReg = baseReg;
			this.code = code;
		}

		// Token: 0x0600232F RID: 9007 RVA: 0x000758F8 File Offset: 0x00073AF8
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.rm + decoder.state.extraBaseRegisterBaseEVEX) + this.baseReg;
			if ((decoder.state.zs.flags & StateFlags.b & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.Op1Register = (int)decoder.state.vvvv + this.baseReg;
			instruction.Op2Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase + decoder.state.extraRegisterBaseEVEX) + this.baseReg;
		}

		// Token: 0x04003657 RID: 13911
		private readonly Register baseReg;

		// Token: 0x04003658 RID: 13912
		private readonly Code code;
	}
}
