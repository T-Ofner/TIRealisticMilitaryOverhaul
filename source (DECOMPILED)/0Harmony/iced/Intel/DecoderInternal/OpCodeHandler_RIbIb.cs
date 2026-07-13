using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000753 RID: 1875
	internal sealed class OpCodeHandler_RIbIb : OpCodeHandlerModRM
	{
		// Token: 0x06002483 RID: 9347 RVA: 0x0007C63B File Offset: 0x0007A83B
		public OpCodeHandler_RIbIb(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002484 RID: 9348 RVA: 0x0007C64C File Offset: 0x0007A84C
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
			instruction.Op2Kind = OpKind.Immediate8_2nd;
			instruction.InternalImmediate8_2nd = decoder.ReadByte();
		}

		// Token: 0x0400378D RID: 14221
		private readonly Code code;
	}
}
