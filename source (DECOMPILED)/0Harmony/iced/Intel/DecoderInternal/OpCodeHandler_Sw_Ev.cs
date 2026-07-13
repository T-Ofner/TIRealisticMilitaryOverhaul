using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000728 RID: 1832
	internal sealed class OpCodeHandler_Sw_Ev : OpCodeHandlerModRM
	{
		// Token: 0x06002426 RID: 9254 RVA: 0x0007AADF File Offset: 0x00078CDF
		public OpCodeHandler_Sw_Ev(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x06002427 RID: 9255 RVA: 0x0007AAF8 File Offset: 0x00078CF8
		[NullableContext(1)]
		public unsafe override void Decode(Decoder decoder, ref Instruction instruction)
		{
			UIntPtr uintPtr = (UIntPtr)decoder.state.operandSize;
			instruction.InternalSetCodeNoCheck((Code)(*((ref this.codes.codes.FixedElementField) + (UIntPtr)((ulong)uintPtr * 2UL))));
			Register register = decoder.ReadOpSegReg();
			if (decoder.invalidCheckMask != 0U && register == Register.CS)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.Op0Register = register;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = ((int)uintPtr << 4) + (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.AX;
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003747 RID: 14151
		private readonly Code3 codes;
	}
}
