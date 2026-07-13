using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006F2 RID: 1778
	internal sealed class OpCodeHandler_Gv_Ev2 : OpCodeHandlerModRM
	{
		// Token: 0x060023B7 RID: 9143 RVA: 0x00078383 File Offset: 0x00076583
		public OpCodeHandler_Gv_Ev2(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x060023B8 RID: 9144 RVA: 0x0007839C File Offset: 0x0007659C
		[NullableContext(1)]
		public unsafe override void Decode(Decoder decoder, ref Instruction instruction)
		{
			UIntPtr uintPtr = (UIntPtr)decoder.state.operandSize;
			instruction.InternalSetCodeNoCheck((Code)(*((ref this.codes.codes.FixedElementField) + (UIntPtr)((ulong)uintPtr * 2UL))));
			instruction.Op0Register = ((int)uintPtr << 4) + (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.AX;
			if (decoder.state.mod != 3U)
			{
				instruction.Op1Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction);
				return;
			}
			uint num = decoder.state.rm + decoder.state.zs.extraBaseRegisterBase;
			if (decoder.state.operandSize != OpSize.Size16)
			{
				instruction.Op1Register = (int)num + Register.EAX;
				return;
			}
			instruction.Op1Register = (int)num + Register.AX;
		}

		// Token: 0x040036D9 RID: 14041
		private readonly Code3 codes;
	}
}
