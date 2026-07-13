using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000754 RID: 1876
	internal sealed class OpCodeHandler_RIb : OpCodeHandlerModRM
	{
		// Token: 0x06002485 RID: 9349 RVA: 0x0007C6C6 File Offset: 0x0007A8C6
		public OpCodeHandler_RIb(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x0007C6D8 File Offset: 0x0007A8D8
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			if (decoder.state.mod == 3U)
			{
				instruction.Op0Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.XMM0;
			}
			else
			{
				decoder.SetInvalidInstruction();
			}
			instruction.Op1Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x0400378E RID: 14222
		private readonly Code code;
	}
}
