using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000743 RID: 1859
	internal sealed class OpCodeHandler_VM : OpCodeHandlerModRM
	{
		// Token: 0x06002462 RID: 9314 RVA: 0x0007BC80 File Offset: 0x00079E80
		public OpCodeHandler_VM(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x0007BC90 File Offset: 0x00079E90
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.XMM0;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003777 RID: 14199
		private readonly Code code;
	}
}
