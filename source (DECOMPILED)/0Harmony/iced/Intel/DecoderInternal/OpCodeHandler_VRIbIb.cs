using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000752 RID: 1874
	internal sealed class OpCodeHandler_VRIbIb : OpCodeHandlerModRM
	{
		// Token: 0x06002481 RID: 9345 RVA: 0x0007C58C File Offset: 0x0007A78C
		public OpCodeHandler_VRIbIb(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002482 RID: 9346 RVA: 0x0007C59C File Offset: 0x0007A79C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.XMM0;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.XMM0;
			}
			else
			{
				decoder.SetInvalidInstruction();
			}
			instruction.Op2Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
			instruction.Op3Kind = OpKind.Immediate8_2nd;
			instruction.InternalImmediate8_2nd = decoder.ReadByte();
		}

		// Token: 0x0400378C RID: 14220
		private readonly Code code;
	}
}
