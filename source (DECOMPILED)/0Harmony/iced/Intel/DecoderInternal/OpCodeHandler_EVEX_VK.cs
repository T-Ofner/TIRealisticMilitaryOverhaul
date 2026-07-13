using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006A5 RID: 1701
	internal sealed class OpCodeHandler_EVEX_VK : OpCodeHandlerModRM
	{
		// Token: 0x06002318 RID: 8984 RVA: 0x00074CF6 File Offset: 0x00072EF6
		public OpCodeHandler_EVEX_VK(Register baseReg, Code code)
		{
			this.baseReg = baseReg;
			this.code = code;
		}

		// Token: 0x06002319 RID: 8985 RVA: 0x00074D0C File Offset: 0x00072F0C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((((decoder.state.zs.flags & (StateFlags.b | StateFlags.z)) | (StateFlags)decoder.state.vvvv_invalidCheck | (StateFlags)decoder.state.aaa) & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase + decoder.state.extraRegisterBaseEVEX) + this.baseReg;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)decoder.state.rm + Register.K0;
				return;
			}
			decoder.SetInvalidInstruction();
		}

		// Token: 0x0400362E RID: 13870
		private readonly Register baseReg;

		// Token: 0x0400362F RID: 13871
		private readonly Code code;
	}
}
