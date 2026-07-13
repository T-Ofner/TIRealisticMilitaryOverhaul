using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006A6 RID: 1702
	internal sealed class OpCodeHandler_EVEX_KR : OpCodeHandlerModRM
	{
		// Token: 0x0600231A RID: 8986 RVA: 0x00074DC0 File Offset: 0x00072FC0
		public OpCodeHandler_EVEX_KR(Register baseReg, Code code)
		{
			this.baseReg = baseReg;
			this.code = code;
		}

		// Token: 0x0600231B RID: 8987 RVA: 0x00074DD8 File Offset: 0x00072FD8
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((((decoder.state.zs.flags & (StateFlags.b | StateFlags.z)) | (StateFlags)decoder.state.vvvv_invalidCheck | (StateFlags)decoder.state.aaa | (StateFlags)decoder.state.zs.extraRegisterBase | (StateFlags)decoder.state.extraRegisterBaseEVEX) & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)decoder.state.reg + Register.K0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.extraBaseRegisterBaseEVEX) + this.baseReg;
				return;
			}
			decoder.SetInvalidInstruction();
		}

		// Token: 0x04003630 RID: 13872
		private readonly Register baseReg;

		// Token: 0x04003631 RID: 13873
		private readonly Code code;
	}
}
