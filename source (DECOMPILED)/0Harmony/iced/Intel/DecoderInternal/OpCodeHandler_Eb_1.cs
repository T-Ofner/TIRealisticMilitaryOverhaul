using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000737 RID: 1847
	internal sealed class OpCodeHandler_Eb_1 : OpCodeHandlerModRM
	{
		// Token: 0x06002445 RID: 9285 RVA: 0x0007B411 File Offset: 0x00079611
		public OpCodeHandler_Eb_1(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002446 RID: 9286 RVA: 0x0007B420 File Offset: 0x00079620
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = 1U;
			decoder.state.zs.flags = decoder.state.zs.flags | StateFlags.NoImm;
			if (decoder.state.mod == 3U)
			{
				uint num = decoder.state.rm + decoder.state.zs.extraBaseRegisterBase;
				if ((decoder.state.zs.flags & StateFlags.HasRex) != (StateFlags)0U && num >= 4U)
				{
					num += 4U;
				}
				instruction.Op0Register = (int)num + Register.AL;
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003764 RID: 14180
		private readonly Code code;
	}
}
