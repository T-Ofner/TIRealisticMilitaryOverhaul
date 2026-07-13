using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000751 RID: 1873
	internal sealed class OpCodeHandler_VWIb : OpCodeHandlerModRM
	{
		// Token: 0x0600247E RID: 9342 RVA: 0x0007C4A3 File Offset: 0x0007A6A3
		public OpCodeHandler_VWIb(Code code)
		{
			this.codeW0 = code;
			this.codeW1 = code;
		}

		// Token: 0x0600247F RID: 9343 RVA: 0x0007C4B9 File Offset: 0x0007A6B9
		public OpCodeHandler_VWIb(Code codeW0, Code codeW1)
		{
			this.codeW0 = codeW0;
			this.codeW1 = codeW1;
		}

		// Token: 0x06002480 RID: 9344 RVA: 0x0007C4D0 File Offset: 0x0007A6D0
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.zs.flags & StateFlags.W) != (StateFlags)0U)
			{
				instruction.InternalSetCodeNoCheck(this.codeW1);
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.codeW0);
			}
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.XMM0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.XMM0;
			}
			else
			{
				instruction.Op1Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction);
			}
			instruction.Op2Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x0400378A RID: 14218
		private readonly Code codeW0;

		// Token: 0x0400378B RID: 14219
		private readonly Code codeW1;
	}
}
