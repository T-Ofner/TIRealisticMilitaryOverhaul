using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000707 RID: 1799
	internal sealed class OpCodeHandler_Simple5 : OpCodeHandler
	{
		// Token: 0x060023E2 RID: 9186 RVA: 0x000795B7 File Offset: 0x000777B7
		public OpCodeHandler_Simple5(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x000795D0 File Offset: 0x000777D0
		[NullableContext(1)]
		public unsafe override void Decode(Decoder decoder, ref Instruction instruction)
		{
			UIntPtr uintPtr = (UIntPtr)decoder.state.addressSize;
			instruction.InternalSetCodeNoCheck((Code)(*((ref this.codes.codes.FixedElementField) + (UIntPtr)((ulong)uintPtr * 2UL))));
		}

		// Token: 0x0400370C RID: 14092
		private readonly Code3 codes;
	}
}
