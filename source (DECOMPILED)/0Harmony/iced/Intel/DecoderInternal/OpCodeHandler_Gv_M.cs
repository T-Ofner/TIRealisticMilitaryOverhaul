using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000727 RID: 1831
	internal sealed class OpCodeHandler_Gv_M : OpCodeHandlerModRM
	{
		// Token: 0x06002424 RID: 9252 RVA: 0x0007AA3F File Offset: 0x00078C3F
		public OpCodeHandler_Gv_M(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x06002425 RID: 9253 RVA: 0x0007AA58 File Offset: 0x00078C58
		[NullableContext(1)]
		public unsafe override void Decode(Decoder decoder, ref Instruction instruction)
		{
			UIntPtr uintPtr = (UIntPtr)decoder.state.operandSize;
			instruction.InternalSetCodeNoCheck((Code)(*((ref this.codes.codes.FixedElementField) + (UIntPtr)((ulong)uintPtr * 2UL))));
			instruction.Op0Register = ((int)uintPtr << 4) + (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.AX;
			if (decoder.state.mod < 3U)
			{
				instruction.Op1Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction);
				return;
			}
			decoder.SetInvalidInstruction();
		}

		// Token: 0x04003746 RID: 14150
		private readonly Code3 codes;
	}
}
