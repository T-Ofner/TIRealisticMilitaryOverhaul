using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000725 RID: 1829
	internal sealed class OpCodeHandler_Ev_Sw : OpCodeHandlerModRM
	{
		// Token: 0x06002420 RID: 9248 RVA: 0x0007A94E File Offset: 0x00078B4E
		public OpCodeHandler_Ev_Sw(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x06002421 RID: 9249 RVA: 0x0007A964 File Offset: 0x00078B64
		[NullableContext(1)]
		public unsafe override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.Op1Register = decoder.ReadOpSegReg();
			UIntPtr uintPtr = (UIntPtr)decoder.state.operandSize;
			instruction.InternalSetCodeNoCheck((Code)(*((ref this.codes.codes.FixedElementField) + (UIntPtr)((ulong)uintPtr * 2UL))));
			if (decoder.state.mod == 3U)
			{
				instruction.Op0Register = ((int)uintPtr << 4) + (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.AX;
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003744 RID: 14148
		private readonly Code3 codes;
	}
}
