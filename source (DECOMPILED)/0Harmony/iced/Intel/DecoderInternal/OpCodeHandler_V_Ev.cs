using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000750 RID: 1872
	internal sealed class OpCodeHandler_V_Ev : OpCodeHandlerModRM
	{
		// Token: 0x0600247C RID: 9340 RVA: 0x0007C3E9 File Offset: 0x0007A5E9
		public OpCodeHandler_V_Ev(Code codeW0, Code codeW1)
		{
			this.codeW0 = codeW0;
			this.codeW1 = codeW1;
		}

		// Token: 0x0600247D RID: 9341 RVA: 0x0007C400 File Offset: 0x0007A600
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			Register register;
			if (decoder.state.operandSize != OpSize.Size64)
			{
				instruction.InternalSetCodeNoCheck(this.codeW0);
				register = Register.EAX;
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.codeW1);
				register = Register.RAX;
			}
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.XMM0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + register;
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003788 RID: 14216
		private readonly Code codeW0;

		// Token: 0x04003789 RID: 14217
		private readonly Code codeW1;
	}
}
