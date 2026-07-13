using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000774 RID: 1908
	internal sealed class OpCodeHandler_VEX_MV : OpCodeHandlerModRM
	{
		// Token: 0x060024C6 RID: 9414 RVA: 0x0007DEB9 File Offset: 0x0007C0B9
		public OpCodeHandler_VEX_MV(Register baseReg, Code code)
		{
			this.baseReg = baseReg;
			this.code = code;
		}

		// Token: 0x060024C7 RID: 9415 RVA: 0x0007DED0 File Offset: 0x0007C0D0
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.vvvv_invalidCheck & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + this.baseReg;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040037C8 RID: 14280
		private readonly Register baseReg;

		// Token: 0x040037C9 RID: 14281
		private readonly Code code;
	}
}
