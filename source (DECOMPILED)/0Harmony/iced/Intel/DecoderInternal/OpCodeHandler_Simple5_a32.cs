using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000708 RID: 1800
	internal sealed class OpCodeHandler_Simple5_a32 : OpCodeHandler
	{
		// Token: 0x060023E4 RID: 9188 RVA: 0x00079608 File Offset: 0x00077808
		public OpCodeHandler_Simple5_a32(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x00079620 File Offset: 0x00077820
		[NullableContext(1)]
		public unsafe override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.state.addressSize != OpSize.Size32 && decoder.invalidCheckMask != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			UIntPtr uintPtr = (UIntPtr)decoder.state.addressSize;
			instruction.InternalSetCodeNoCheck((Code)(*((ref this.codes.codes.FixedElementField) + (UIntPtr)((ulong)uintPtr * 2UL))));
		}

		// Token: 0x0400370D RID: 14093
		private readonly Code3 codes;
	}
}
