using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006ED RID: 1773
	internal sealed class OpCodeHandler_Gv_Ev : OpCodeHandlerModRM
	{
		// Token: 0x060023AD RID: 9133 RVA: 0x00077FEB File Offset: 0x000761EB
		public OpCodeHandler_Gv_Ev(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x060023AE RID: 9134 RVA: 0x00078004 File Offset: 0x00076204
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
			instruction.Op1Register = ((int)uintPtr << 4) + (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.AX;
		}

		// Token: 0x040036D4 RID: 14036
		private readonly Code3 codes;
	}
}
