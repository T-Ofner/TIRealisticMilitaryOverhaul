using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200076D RID: 1901
	internal sealed class OpCodeHandler_VEX_VHEv : OpCodeHandlerModRM
	{
		// Token: 0x060024B7 RID: 9399 RVA: 0x0007D8DB File Offset: 0x0007BADB
		public OpCodeHandler_VEX_VHEv(Register baseReg, Code codeW0, Code codeW1)
		{
			this.baseReg = baseReg;
			this.codeW0 = codeW0;
			this.codeW1 = codeW1;
		}

		// Token: 0x060024B8 RID: 9400 RVA: 0x0007D8F8 File Offset: 0x0007BAF8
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
				return;
			}
			instruction.Op2Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040037B6 RID: 14262
		private readonly Register baseReg;

		// Token: 0x040037B7 RID: 14263
		private readonly Code codeW0;

		// Token: 0x040037B8 RID: 14264
		private readonly Code codeW1;
	}
}
