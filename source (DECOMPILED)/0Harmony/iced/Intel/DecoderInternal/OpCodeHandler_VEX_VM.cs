using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000773 RID: 1907
	internal sealed class OpCodeHandler_VEX_VM : OpCodeHandlerModRM
	{
		// Token: 0x060024C4 RID: 9412 RVA: 0x0007DE20 File Offset: 0x0007C020
		public OpCodeHandler_VEX_VM(Register baseReg, Code code)
		{
			this.baseReg = baseReg;
			this.code = code;
		}

		// Token: 0x060024C5 RID: 9413 RVA: 0x0007DE38 File Offset: 0x0007C038
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.vvvv_invalidCheck & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + this.baseReg;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040037C6 RID: 14278
		private readonly Register baseReg;

		// Token: 0x040037C7 RID: 14279
		private readonly Code code;
	}
}
