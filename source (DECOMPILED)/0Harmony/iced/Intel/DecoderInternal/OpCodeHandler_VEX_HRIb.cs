using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000781 RID: 1921
	internal sealed class OpCodeHandler_VEX_HRIb : OpCodeHandlerModRM
	{
		// Token: 0x060024E4 RID: 9444 RVA: 0x0007E922 File Offset: 0x0007CB22
		public OpCodeHandler_VEX_HRIb(Register baseReg, Code code)
		{
			this.baseReg = baseReg;
			this.code = code;
		}

		// Token: 0x060024E5 RID: 9445 RVA: 0x0007E938 File Offset: 0x0007CB38
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)decoder.state.vvvv + this.baseReg;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + this.baseReg;
			}
			else
			{
				decoder.SetInvalidInstruction();
			}
			instruction.Op2Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x040037EA RID: 14314
		private readonly Register baseReg;

		// Token: 0x040037EB RID: 14315
		private readonly Code code;
	}
}
