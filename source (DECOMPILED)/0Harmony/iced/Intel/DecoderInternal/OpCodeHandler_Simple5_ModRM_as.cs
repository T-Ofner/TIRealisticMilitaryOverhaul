using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000709 RID: 1801
	internal sealed class OpCodeHandler_Simple5_ModRM_as : OpCodeHandlerModRM
	{
		// Token: 0x060023E6 RID: 9190 RVA: 0x00079674 File Offset: 0x00077874
		public OpCodeHandler_Simple5_ModRM_as(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x0007968C File Offset: 0x0007788C
		[NullableContext(1)]
		public unsafe override void Decode(Decoder decoder, ref Instruction instruction)
		{
			UIntPtr uintPtr = (UIntPtr)decoder.state.addressSize;
			instruction.InternalSetCodeNoCheck((Code)(*((ref this.codes.codes.FixedElementField) + (UIntPtr)((ulong)uintPtr * 2UL))));
			instruction.Op0Register = ((int)uintPtr << 4) + (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.AX;
		}

		// Token: 0x0400370E RID: 14094
		private readonly Code3 codes;
	}
}
