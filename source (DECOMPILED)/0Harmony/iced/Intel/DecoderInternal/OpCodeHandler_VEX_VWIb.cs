using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000778 RID: 1912
	internal sealed class OpCodeHandler_VEX_VWIb : OpCodeHandlerModRM
	{
		// Token: 0x060024CE RID: 9422 RVA: 0x0007E172 File Offset: 0x0007C372
		public OpCodeHandler_VEX_VWIb(Register baseReg, Code code)
		{
			this.baseReg1 = baseReg;
			this.baseReg2 = baseReg;
			this.codeW0 = code;
			this.codeW1 = code;
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x0007E196 File Offset: 0x0007C396
		public OpCodeHandler_VEX_VWIb(Register baseReg, Code codeW0, Code codeW1)
		{
			this.baseReg1 = baseReg;
			this.baseReg2 = baseReg;
			this.codeW0 = codeW0;
			this.codeW1 = codeW1;
		}

		// Token: 0x060024D0 RID: 9424 RVA: 0x0007E1BC File Offset: 0x0007C3BC
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.vvvv_invalidCheck & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			if ((decoder.state.zs.flags & (StateFlags)decoder.is64bMode_and_W) != (StateFlags)0U)
			{
				instruction.InternalSetCodeNoCheck(this.codeW1);
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.codeW0);
			}
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + this.baseReg1;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + this.baseReg2;
			}
			else
			{
				instruction.Op1Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction);
			}
			instruction.Op2Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x040037CF RID: 14287
		private readonly Register baseReg1;

		// Token: 0x040037D0 RID: 14288
		private readonly Register baseReg2;

		// Token: 0x040037D1 RID: 14289
		private readonly Code codeW0;

		// Token: 0x040037D2 RID: 14290
		private readonly Code codeW1;
	}
}
