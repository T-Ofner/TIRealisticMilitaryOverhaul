using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200076E RID: 1902
	internal sealed class OpCodeHandler_VEX_VHEvIb : OpCodeHandlerModRM
	{
		// Token: 0x060024B9 RID: 9401 RVA: 0x0007D9C2 File Offset: 0x0007BBC2
		public OpCodeHandler_VEX_VHEvIb(Register baseReg, Code codeW0, Code codeW1)
		{
			this.baseReg = baseReg;
			this.codeW0 = codeW0;
			this.codeW1 = codeW1;
		}

		// Token: 0x060024BA RID: 9402 RVA: 0x0007D9E0 File Offset: 0x0007BBE0
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			Register register;
			if ((decoder.state.zs.flags & (StateFlags)decoder.is64bMode_and_W) != (StateFlags)0U)
			{
				instruction.InternalSetCodeNoCheck(this.codeW1);
				register = Register.RAX;
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.codeW0);
				register = Register.EAX;
			}
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + this.baseReg;
			instruction.Op1Register = (int)decoder.state.vvvv + this.baseReg;
			if (decoder.state.mod == 3U)
			{
				instruction.Op2Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + register;
			}
			else
			{
				instruction.Op2Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction);
			}
			instruction.Op3Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x040037B9 RID: 14265
		private readonly Register baseReg;

		// Token: 0x040037BA RID: 14266
		private readonly Code codeW0;

		// Token: 0x040037BB RID: 14267
		private readonly Code codeW1;
	}
}
